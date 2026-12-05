"""
CV Foto Duzenleyici - PROFESYONEL v2
- Maske temizleme (largest connected component + erode kucuk artefaktlar)
- Yuze ozel guclu yumusatma (kirisiklik azaltma)
- Frequency separation + skin-only mask
- Profesyonel arka planlar
"""

import cv2
import numpy as np
from PIL import Image, ImageFilter, ImageDraw
from rembg import remove, new_session
import sys
import os

_session = None
def get_session():
    global _session
    if _session is None:
        _session = new_session("u2net_human_seg")
    return _session


def detect_face(img_bgr):
    gray = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2GRAY)
    cascade = cv2.CascadeClassifier(cv2.data.haarcascades + "haarcascade_frontalface_default.xml")
    faces = cascade.detectMultiScale(gray, scaleFactor=1.15, minNeighbors=5, minSize=(80, 80))
    if len(faces) == 0:
        return None
    return sorted(faces, key=lambda f: f[2]*f[3], reverse=True)[0]


def smart_crop(img_bgr, ratio=3/4):
    h, w = img_bgr.shape[:2]
    face = detect_face(img_bgr)
    if face is None:
        target_w = int(h * ratio)
        if target_w <= w:
            x = (w - target_w) // 2
            return img_bgr[:, x:x+target_w]
        return img_bgr
    fx, fy, fw, fh = face
    cx, cy = fx + fw//2, fy + fh//2
    crop_h = min(int(fh * 3.8), h)
    crop_w = min(int(crop_h * ratio), w)
    cy1 = max(0, min(cy - int(crop_h * 0.38), h - crop_h))
    cx1 = max(0, min(cx - crop_w//2, w - crop_w))
    return img_bgr[cy1:cy1+crop_h, cx1:cx1+crop_w]


def skin_mask(img_bgr):
    """Cilt rengini tespit et (YCrCb uzayinda)"""
    ycrcb = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2YCrCb)
    lower = np.array([0, 133, 77], dtype=np.uint8)
    upper = np.array([255, 173, 127], dtype=np.uint8)
    mask = cv2.inRange(ycrcb, lower, upper)
    mask = cv2.morphologyEx(mask, cv2.MORPH_CLOSE, np.ones((5,5), np.uint8))
    mask = cv2.GaussianBlur(mask, (15, 15), 0)
    return mask


def smooth_skin_balanced(img_bgr, face_rect=None):
    """
    Dengeli ten yumusatma - kirisiklik azaltir ama gozleri/detayi korur.
    Frequency separation + cilt maskesi + yuz bolgesinde ek pass.
    """
    img_f = img_bgr.astype(np.float32)

    # Orta blur ile low/high ayir
    low = cv2.GaussianBlur(img_f, (0, 0), sigmaX=8)
    high = img_f - low

    # Low'da renk lekelerini temizle
    low_u8 = np.clip(low, 0, 255).astype(np.uint8)
    low_clean = cv2.bilateralFilter(low_u8, 15, 50, 50).astype(np.float32)

    # High frekansi parcala: ince detay (gozler) + orta (kirisiklik)
    high_fine = cv2.GaussianBlur(high, (0, 0), sigmaX=1.2)  # ince detay korunacak
    high_mid = high - high_fine  # kirisiklikler bunda

    # Orta frekansi azalt
    high_mid_suppressed = high_mid * 0.35

    # Birlestir: low temiz + zayifletilmis mid + tam ince detay
    smoothed = low_clean + high_mid_suppressed + high_fine
    smoothed = np.clip(smoothed, 0, 255).astype(np.uint8)

    # Cilt maskesi ile karistir
    skin = skin_mask(img_bgr).astype(np.float32) / 255.0 * 0.85
    skin_3ch = np.stack([skin]*3, axis=-1)
    blended = (smoothed.astype(np.float32) * skin_3ch +
               img_bgr.astype(np.float32) * (1 - skin_3ch))
    blended = np.clip(blended, 0, 255).astype(np.uint8)

    # Yuz bolgesinde ek bilateral (alın/yanak bölgesi - göz/ağız bölgesini dışla)
    if face_rect is not None:
        fx, fy, fw, fh = face_rect
        # Alın bölgesi (göz hizasının üstü)
        forehead_y1 = max(0, fy - int(fh*0.1))
        forehead_y2 = fy + int(fh * 0.35)
        fx1 = max(0, fx + int(fw*0.1))
        fx2 = min(blended.shape[1], fx + fw - int(fw*0.1))

        if forehead_y2 > forehead_y1 and fx2 > fx1:
            roi = blended[forehead_y1:forehead_y2, fx1:fx2]
            roi_smooth = cv2.bilateralFilter(roi, 12, 45, 45)
            blended[forehead_y1:forehead_y2, fx1:fx2] = cv2.addWeighted(roi_smooth, 0.75, roi, 0.25, 0)

        # Yanak bölgesi (ağzın iki yanı)
        cheek_y1 = fy + int(fh * 0.5)
        cheek_y2 = fy + int(fh * 0.85)
        if cheek_y2 > cheek_y1:
            roi = blended[cheek_y1:cheek_y2, fx1:fx2]
            roi_smooth = cv2.bilateralFilter(roi, 12, 40, 40)
            blended[cheek_y1:cheek_y2, fx1:fx2] = cv2.addWeighted(roi_smooth, 0.7, roi, 0.3, 0)

    return blended


def sharpen_subtle(img_bgr):
    blurred = cv2.GaussianBlur(img_bgr, (0, 0), 1.5)
    return cv2.addWeighted(img_bgr, 1.25, blurred, -0.25, 0)


def color_grade(img_bgr):
    lab = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2LAB).astype(np.float32)
    l, a, b = cv2.split(lab)
    clahe = cv2.createCLAHE(clipLimit=1.0, tileGridSize=(8, 8))
    l = clahe.apply(l.astype(np.uint8)).astype(np.float32)
    a = a + 2
    b = b + 3
    lab = cv2.merge([l, a, b])
    result = cv2.cvtColor(np.clip(lab, 0, 255).astype(np.uint8), cv2.COLOR_LAB2BGR)
    hsv = cv2.cvtColor(result, cv2.COLOR_BGR2HSV).astype(np.float32)
    hsv[..., 1] = np.clip(hsv[..., 1] * 1.07, 0, 255)
    return cv2.cvtColor(hsv.astype(np.uint8), cv2.COLOR_HSV2BGR)


def remove_bg_ai(img_bgr):
    img_rgb = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2RGB)
    pil_in = Image.fromarray(img_rgb)
    pil_out = remove(pil_in, session=get_session(),
                     alpha_matting=True,
                     alpha_matting_foreground_threshold=250,
                     alpha_matting_background_threshold=10,
                     alpha_matting_erode_size=8)
    return np.array(pil_out.split()[3])


def clean_mask(alpha):
    """
    Maske temizleme:
    1. Esik uygula -> binary
    2. En buyuk connected component'i koru (kucuk artefaktlari kaldir)
    3. Morphological close ile delikleri kapat
    4. Erode ile kenari icer al (background leak)
    5. Yumusak feather
    """
    # Binary
    _, binary = cv2.threshold(alpha, 50, 255, cv2.THRESH_BINARY)

    # Largest connected component
    num_labels, labels, stats, _ = cv2.connectedComponentsWithStats(binary, connectivity=8)
    if num_labels > 1:
        # En buyuk (label 0 = background)
        sizes = stats[1:, cv2.CC_STAT_AREA]
        largest_label = 1 + np.argmax(sizes)
        binary = np.where(labels == largest_label, 255, 0).astype(np.uint8)

    # Delikleri kapat
    kernel = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (7, 7))
    binary = cv2.morphologyEx(binary, cv2.MORPH_CLOSE, kernel, iterations=2)

    # Hafif erode (background leak'i icer al)
    erode_kernel = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (3, 3))
    binary = cv2.erode(binary, erode_kernel, iterations=2)

    # Alpha'yi maskele (binary 0 ise alpha 0, degilse orijinal alpha)
    alpha_clean = np.where(binary > 0, alpha, 0).astype(np.uint8)

    # Hafif blur (feather)
    alpha_clean = cv2.GaussianBlur(alpha_clean, (3, 3), 1.0)

    # Kenarda yumusak gecisi guclendir
    alpha_clean = cv2.GaussianBlur(alpha_clean, (5, 5), 1.5)

    return alpha_clean


def create_bg(size, style):
    w, h = size
    palettes = {
        "corporate_blue": {"center": (45, 75, 130), "edge": (15, 25, 55)},
        "executive_black": {"center": (55, 58, 65), "edge": (18, 20, 25)},
        "studio_gray": {"center": (155, 158, 165), "edge": (75, 78, 85)},
        "warm_charcoal": {"center": (75, 65, 60), "edge": (30, 25, 22)},
        "soft_white": {"center": (250, 250, 252), "edge": (200, 205, 215)},
        "linkedin_blue": {"center": (40, 95, 165), "edge": (10, 35, 80)},
    }
    p = palettes.get(style, palettes["corporate_blue"])
    cx, cy = w // 2, int(h * 0.35)
    max_r = np.sqrt(w**2 + h**2) / 1.4
    yy, xx = np.mgrid[0:h, 0:w]
    t = np.clip(np.sqrt((xx-cx)**2 + (yy-cy)**2) / max_r, 0, 1) ** 1.3
    arr = np.zeros((h, w, 3), dtype=np.float32)
    for i in range(3):
        arr[..., i] = p["center"][i] * (1 - t) + p["edge"][i] * t
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8))


def add_shadow(person_rgba):
    w, h = person_rgba.size
    alpha = person_rgba.split()[3]
    shadow_alpha = Image.new("L", (w + 40, h + 40), 0)
    shadow_alpha.paste(alpha, (24, 24))
    shadow_alpha = shadow_alpha.filter(ImageFilter.GaussianBlur(20))
    shadow_alpha = shadow_alpha.point(lambda x: int(x * 0.4))
    shadow_rgba = Image.new("RGBA", shadow_alpha.size, (0, 0, 0, 0))
    shadow_rgba.putalpha(shadow_alpha)
    return shadow_rgba


def apply_vignette(img_pil):
    w, h = img_pil.size
    vignette = Image.new("L", (w, h), 0)
    vdraw = ImageDraw.Draw(vignette)
    for i in range(60):
        v = int(255 * (1 - i/60) ** 2)
        vdraw.rectangle([i, i, w-i, h-i], outline=v)
    vignette = vignette.filter(ImageFilter.GaussianBlur(40))
    arr = np.array(img_pil).astype(np.float32)
    vig = np.array(vignette).astype(np.float32) / 255.0
    for c in range(3):
        arr[..., c] *= (0.78 + 0.22 * vig)
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8))


def process(input_path, output_dir, styles):
    print(f"\n=== {input_path} ===")
    img_bgr = cv2.imread(input_path)
    if img_bgr is None:
        raise FileNotFoundError(input_path)

    h, w = img_bgr.shape[:2]
    if max(h, w) > 1400:
        s = 1400 / max(h, w)
        img_bgr = cv2.resize(img_bgr, (int(w*s), int(h*s)), interpolation=cv2.INTER_AREA)

    print("[1/7] Akilli portre kirpma...")
    img_crop = smart_crop(img_bgr, ratio=3/4)
    face = detect_face(img_crop)
    if face is not None:
        print(f"  Yuz: {face[2]}x{face[3]}")

    # Once arka plan (NET goruntude rembg daha iyi calisir)
    print("[2/7] AI arka plan kaldirma (NET goruntude)...")
    alpha = remove_bg_ai(img_crop)

    print("[3/7] Maske TEMIZLEME (artefaktlari kaldir)...")
    alpha_clean = clean_mask(alpha)

    print("[4/7] Dengeli ten yumusatma (kirisiklik azaltma)...")
    img_smooth = smooth_skin_balanced(img_crop, face)

    print("[5/7] Hafif detay keskinlestirme...")
    img_sharp = sharpen_subtle(img_smooth)

    print("[6/7] Renk graduasyonu...")
    img_graded = color_grade(img_sharp)

    print("[7/7] Arka planlar + final...")
    img_rgb = cv2.cvtColor(img_graded, cv2.COLOR_BGR2RGB)
    pil_person = Image.fromarray(img_rgb).convert("RGBA")
    pil_person.putalpha(Image.fromarray(alpha_clean))

    base = os.path.splitext(os.path.basename(input_path))[0]
    results = []

    # Seffaf PNG (temiz maske)
    png_path = os.path.join(output_dir, f"{base}_V2_transparent.png")
    pil_person.save(png_path, "PNG")
    print(f"  > {png_path}")
    results.append(png_path)

    for style in styles:
        bg = create_bg(pil_person.size, style).convert("RGBA")
        shadow = add_shadow(pil_person)
        bg_with_shadow = bg.copy()
        sx = (bg.size[0] - shadow.size[0]) // 2
        sy = (bg.size[1] - shadow.size[1]) // 2 + 5
        bg_with_shadow.paste(shadow, (sx, sy), shadow)
        composite = Image.alpha_composite(bg_with_shadow, pil_person)
        final = composite.convert("RGB")
        final = final.filter(ImageFilter.UnsharpMask(radius=1.0, percent=50, threshold=2))
        final = apply_vignette(final)
        out_path = os.path.join(output_dir, f"{base}_V2_{style}.jpg")
        final.save(out_path, "JPEG", quality=96, optimize=True)
        results.append(out_path)
        print(f"  > {out_path}")

    return results


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("Kullanim: python cv_photo_pro2.py <resim> [cikti_klasoru]")
        sys.exit(1)
    inp = sys.argv[1]
    out = sys.argv[2] if len(sys.argv) > 2 else os.path.dirname(inp)
    styles = ["corporate_blue", "executive_black", "linkedin_blue", "studio_gray", "soft_white"]
    process(inp, out, styles)
    print("\nTamamlandi!")
