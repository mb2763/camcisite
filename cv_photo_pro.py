"""
CV Foto Duzenleyici - PROFESYONEL versiyon
- AI arka plan kaldirma (U2Net human seg)
- Frequency separation ile dogal ten yumusatma
- Yuz tespiti + akilli vesikalik kirpma (head & shoulders)
- Goz/kas/dudak keskinlestirme (detay koruma)
- Renk graduasyonu (cilt tonu uniform)
- Studyo vinyet + soft glow
- Rafine gradyan arka planlar
"""

import cv2
import numpy as np
from PIL import Image, ImageFilter, ImageDraw, ImageEnhance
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
    """Haar cascade ile yuz tespit et"""
    gray = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2GRAY)
    cascade = cv2.CascadeClassifier(cv2.data.haarcascades + "haarcascade_frontalface_default.xml")
    faces = cascade.detectMultiScale(gray, scaleFactor=1.15, minNeighbors=5, minSize=(80, 80))
    if len(faces) == 0:
        return None
    # En buyuk yuz
    faces = sorted(faces, key=lambda f: f[2]*f[3], reverse=True)
    return faces[0]  # x, y, w, h


def smart_crop_portrait(img_bgr, target_ratio=3/4):
    """Yuze gore vesikalik kirpma (head & shoulders, %30 ust bosluk)"""
    h, w = img_bgr.shape[:2]
    face = detect_face(img_bgr)

    if face is None:
        print("  Yuz tespit edilemedi - merkez kirpma uygulanyor")
        # Merkez kirpma
        return crop_to_ratio(img_bgr, target_ratio)

    fx, fy, fw, fh = face
    print(f"  Yuz tespit edildi: {fw}x{fh} @ ({fx},{fy})")

    # Yuz merkez noktasi
    face_cx = fx + fw // 2
    face_cy = fy + fh // 2

    # Cerceve yuksekligi: yuz yuksekliginin ~3.5 kati (vesikalik orani)
    crop_h = int(fh * 3.8)
    crop_w = int(crop_h * target_ratio)

    # Mevcut goruntuyu asmasin
    crop_h = min(crop_h, h)
    crop_w = min(crop_w, w)

    # Yuz, kirpma kutusunun ust 1/3'unde olsun (klasik portre kompozisyonu)
    crop_y1 = face_cy - int(crop_h * 0.38)
    crop_x1 = face_cx - crop_w // 2

    # Sinir kontrolu
    crop_x1 = max(0, min(crop_x1, w - crop_w))
    crop_y1 = max(0, min(crop_y1, h - crop_h))

    cropped = img_bgr[crop_y1:crop_y1+crop_h, crop_x1:crop_x1+crop_w]
    return cropped


def crop_to_ratio(img, ratio):
    h, w = img.shape[:2]
    target_w = int(h * ratio)
    if target_w <= w:
        x = (w - target_w) // 2
        return img[:, x:x+target_w]
    target_h = int(w / ratio)
    y = (h - target_h) // 2
    return img[y:y+target_h, :]


def frequency_separation_smooth(img_bgr, strength=0.65):
    """Frequency separation: dusuk frekansi (renk/ton) yumusatip yuksek frekansi (detay) korur"""
    img_float = img_bgr.astype(np.float32)

    # Dusuk frekans (genel renk/ton) - guclu blur
    low_freq = cv2.GaussianBlur(img_float, (0, 0), sigmaX=12, sigmaY=12)

    # Yuksek frekans (detay) = orijinal - dusuk
    high_freq = img_float - low_freq

    # Dusuk frekansta cilt rengini uniform yap
    low_smooth = cv2.bilateralFilter(low_freq.astype(np.uint8), d=15, sigmaColor=40, sigmaSpace=40).astype(np.float32)

    # High frequency'i hafif zayflat (lekeleri azalt ama detay kalsin)
    high_attenuated = high_freq * (1.0 - strength * 0.4)

    # Birlestir
    result = low_smooth + high_attenuated
    result = np.clip(result, 0, 255).astype(np.uint8)

    # Orijinal ile karistir (asiri yumusatma engellensin)
    final = cv2.addWeighted(result, 0.75, img_bgr, 0.25, 0)
    return final


def sharpen_face_details(img_bgr, face_rect=None):
    """Yuz bolgesinde gozler/kaslari hafif keskinlestir"""
    # Unsharp mask - sadece detay bandinda
    blurred = cv2.GaussianBlur(img_bgr, (0, 0), 2.0)
    sharpened = cv2.addWeighted(img_bgr, 1.35, blurred, -0.35, 0)
    return sharpened


def color_grade(img_bgr):
    """Profesyonel renk graduasyonu - hafif sicaklik + canlilк"""
    # LAB renk uzayina gec
    lab = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2LAB).astype(np.float32)
    l, a, b = cv2.split(lab)

    # L kanali - hafif kontrast (CLAHE)
    clahe = cv2.createCLAHE(clipLimit=1.2, tileGridSize=(8, 8))
    l = clahe.apply(l.astype(np.uint8)).astype(np.float32)

    # a (yesil-kirmizi) - hafif sicaklik
    a = a + 2
    # b (mavi-sari) - hafif sari (cilt tonu iyilestirme)
    b = b + 3

    lab = cv2.merge([l, a, b])
    lab = np.clip(lab, 0, 255).astype(np.uint8)
    result = cv2.cvtColor(lab, cv2.COLOR_LAB2BGR)

    # Doygunluk hafif artir
    hsv = cv2.cvtColor(result, cv2.COLOR_BGR2HSV).astype(np.float32)
    hsv[..., 1] = np.clip(hsv[..., 1] * 1.08, 0, 255)
    result = cv2.cvtColor(hsv.astype(np.uint8), cv2.COLOR_HSV2BGR)

    return result


def remove_bg_ai(img_bgr):
    """rembg ile alpha matting'li arka plan kaldir"""
    img_rgb = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2RGB)
    pil_in = Image.fromarray(img_rgb)
    session = get_session()
    pil_out = remove(pil_in, session=session,
                     alpha_matting=True,
                     alpha_matting_foreground_threshold=250,
                     alpha_matting_background_threshold=10,
                     alpha_matting_erode_size=5)
    alpha = np.array(pil_out.split()[3])
    return alpha


def create_pro_background(size, style):
    """Profesyonel arka plan - radial gradyan + vinyet"""
    w, h = size
    bg = Image.new("RGB", (w, h))

    palettes = {
        "corporate_blue": {
            "center": (45, 75, 130),    # orta mavi
            "edge": (15, 25, 55),        # koyu lacivert kenar
        },
        "executive_black": {
            "center": (55, 58, 65),
            "edge": (18, 20, 25),
        },
        "studio_gray": {
            "center": (155, 158, 165),
            "edge": (75, 78, 85),
        },
        "warm_charcoal": {
            "center": (75, 65, 60),
            "edge": (30, 25, 22),
        },
        "soft_white": {
            "center": (250, 250, 252),
            "edge": (200, 205, 215),
        },
        "linkedin_blue": {
            "center": (40, 95, 165),
            "edge": (10, 35, 80),
        },
    }

    palette = palettes.get(style, palettes["corporate_blue"])
    cx, cy = w // 2, int(h * 0.35)  # Vinyet merkezi yuz hizasinda
    max_r = np.sqrt(w**2 + h**2) / 1.4

    arr = np.zeros((h, w, 3), dtype=np.float32)
    yy, xx = np.mgrid[0:h, 0:w]
    dist = np.sqrt((xx - cx)**2 + (yy - cy)**2)
    t = np.clip(dist / max_r, 0, 1)
    # Yumusak ease-out
    t = t ** 1.3

    for i in range(3):
        arr[..., i] = palette["center"][i] * (1 - t) + palette["edge"][i] * t

    arr = np.clip(arr, 0, 255).astype(np.uint8)
    bg = Image.fromarray(arr)
    return bg


def add_soft_shadow(person_rgba):
    """Yumusak realistik golge"""
    w, h = person_rgba.size
    alpha = person_rgba.split()[3]

    shadow = Image.new("RGBA", (w + 40, h + 40), (0, 0, 0, 0))
    shadow_alpha = Image.new("L", (w + 40, h + 40), 0)
    shadow_alpha.paste(alpha, (24, 24))
    shadow_alpha = shadow_alpha.filter(ImageFilter.GaussianBlur(20))

    # Opacity
    shadow_alpha = shadow_alpha.point(lambda x: int(x * 0.45))

    shadow_rgba = Image.new("RGBA", shadow.size, (0, 0, 0, 0))
    shadow_rgba.putalpha(shadow_alpha)

    return shadow_rgba


def feather_mask(mask, radius=2):
    """Maskeyi hafif feather ile yumusatip kenarlari dogal yap"""
    mask_pil = Image.fromarray(mask)
    mask_pil = mask_pil.filter(ImageFilter.GaussianBlur(radius))
    return np.array(mask_pil)


def process(input_path, output_dir, styles):
    print(f"\n=== {input_path} ===")
    img_bgr = cv2.imread(input_path)
    if img_bgr is None:
        raise FileNotFoundError(input_path)

    # Buyuk goruntuyu kucult
    h, w = img_bgr.shape[:2]
    if max(h, w) > 1400:
        scale = 1400 / max(h, w)
        img_bgr = cv2.resize(img_bgr, (int(w*scale), int(h*scale)), interpolation=cv2.INTER_AREA)

    # 1. AKILLI KIRPMA (head & shoulders)
    print("[1/6] Akilli portre kirpma...")
    img_cropped = smart_crop_portrait(img_bgr, target_ratio=3/4)

    # 2. TEN YUMUSATMA (frequency separation)
    print("[2/6] Frequency separation ten yumusatma...")
    img_smooth = frequency_separation_smooth(img_cropped, strength=0.7)

    # 3. DETAY KESKINLESTIRME
    print("[3/6] Goz/detay keskinlestirme...")
    img_sharp = sharpen_face_details(img_smooth)

    # 4. RENK GRADUASYONU
    print("[4/6] Renk graduasyonu...")
    img_graded = color_grade(img_sharp)

    # 5. ARKA PLAN KALDIRMA (AI)
    print("[5/6] AI arka plan kaldirma...")
    alpha = remove_bg_ai(img_graded)
    alpha = feather_mask(alpha, radius=1.5)

    # PIL RGBA
    img_rgb = cv2.cvtColor(img_graded, cv2.COLOR_BGR2RGB)
    pil_person = Image.fromarray(img_rgb).convert("RGBA")
    pil_person.putalpha(Image.fromarray(alpha))

    # 6. ARKA PLAN UYGULAMA + KAYIT
    print("[6/6] Arka planlar uygulanyor...")
    base = os.path.splitext(os.path.basename(input_path))[0]
    results = []

    for style in styles:
        bg = create_pro_background(pil_person.size, style).convert("RGBA")

        # Golge
        shadow = add_soft_shadow(pil_person)
        # Golgeyi bg uzerine
        bg_with_shadow = Image.new("RGBA", bg.size, (0, 0, 0, 0))
        bg_with_shadow.paste(bg, (0, 0))
        # Shadow biraz buyuk, ortala
        sx = (bg.size[0] - shadow.size[0]) // 2
        sy = (bg.size[1] - shadow.size[1]) // 2 + 5
        bg_with_shadow.paste(shadow, (sx, sy), shadow)

        # Kisi
        composite = Image.alpha_composite(bg_with_shadow, pil_person)
        final = composite.convert("RGB")

        # Final: hafif film grain ve unsharp
        final = final.filter(ImageFilter.UnsharpMask(radius=1.2, percent=60, threshold=2))

        # Hafif vinyet (kenar koyulastirma)
        vignette = Image.new("L", final.size, 0)
        vdraw = ImageDraw.Draw(vignette)
        vw, vh = final.size
        for i in range(60):
            alpha_v = int(255 * (1 - i/60) ** 2)
            vdraw.rectangle([i, i, vw-i, vh-i], outline=alpha_v)
        vignette = vignette.filter(ImageFilter.GaussianBlur(40))
        # Vinyet uygula
        final_arr = np.array(final).astype(np.float32)
        vig_arr = np.array(vignette).astype(np.float32) / 255.0
        for c in range(3):
            final_arr[..., c] *= (0.78 + 0.22 * vig_arr)
        final = Image.fromarray(np.clip(final_arr, 0, 255).astype(np.uint8))

        out_path = os.path.join(output_dir, f"{base}_PRO_{style}.jpg")
        final.save(out_path, "JPEG", quality=96, optimize=True)
        results.append(out_path)
        print(f"  > {out_path}")

    return results


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("Kullanim: python cv_photo_pro.py <resim> [cikti_klasoru]")
        sys.exit(1)

    inp = sys.argv[1]
    out = sys.argv[2] if len(sys.argv) > 2 else os.path.dirname(inp)
    styles = ["corporate_blue", "executive_black", "linkedin_blue", "studio_gray", "warm_charcoal", "soft_white"]
    process(inp, out, styles)
    print("\nTamamlandi!")
