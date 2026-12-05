"""
CV Foto Duzenleyici
- Arka plani profesyonel renk/gradyan ile degistirir
- Yuz/ten yumusatma (bilateral filter + gaussian)
- Oval kesim + golge efekti
- CV icin hazir PNG cikti
"""

import cv2
import numpy as np
from PIL import Image, ImageFilter, ImageDraw
from rembg import remove, new_session
import sys
import os
import io

def load_image(path):
    img = cv2.imread(path)
    if img is None:
        raise FileNotFoundError(f"Resim bulunamadi: {path}")
    return img

_rembg_session = None

def get_rembg_session():
    global _rembg_session
    if _rembg_session is None:
        print("AI modeli yukleniyor (u2net_human_seg - insan portresi icin)...")
        _rembg_session = new_session("u2net_human_seg")
    return _rembg_session

def remove_background_ai(img_bgr):
    """rembg (U2Net AI) ile arka plani kaldir - insan portresi modeli"""
    print("Arka plan kaldiriliyor (AI - U2Net)...")
    img_rgb = cv2.cvtColor(img_bgr, cv2.COLOR_BGR2RGB)
    pil_input = Image.fromarray(img_rgb)

    session = get_rembg_session()
    pil_output = remove(pil_input, session=session, alpha_matting=True,
                        alpha_matting_foreground_threshold=240,
                        alpha_matting_background_threshold=15,
                        alpha_matting_erode_size=8)

    # Alfa kanalini cikar
    alpha = np.array(pil_output.split()[3])
    return alpha.astype(np.float32) / 255.0

def smooth_skin(img):
    """Ten yumusatma - bilateral filter + detay koruma"""
    print("Yuz yumusatiliyor...")

    # Bilateral filter (kenar koruyucu yumusatma)
    smooth = cv2.bilateralFilter(img, d=15, sigmaColor=75, sigmaSpace=75)

    # Tekrar uygula (daha yumusak etki)
    smooth = cv2.bilateralFilter(smooth, d=9, sigmaColor=50, sigmaSpace=50)

    # Detaylari biraz geri karistir (%70 smooth, %30 orijinal)
    result = cv2.addWeighted(smooth, 0.75, img, 0.25, 0)

    # Hafif parlatma (canliliк icin)
    result = cv2.convertScaleAbs(result, alpha=1.05, beta=8)

    return result

def create_professional_bg(size, style="blue_gradient"):
    """Profesyonel CV arka plani olustur"""
    w, h = size
    bg = Image.new("RGB", (w, h))
    draw = ImageDraw.Draw(bg)

    if style == "blue_gradient":
        # Koyu lacivert -> mavi gradyan (LinkedIn tarz)
        for y in range(h):
            ratio = y / h
            r = int(20 + ratio * 30)
            g = int(40 + ratio * 60)
            b = int(90 + ratio * 80)
            draw.line([(0, y), (w, y)], fill=(r, g, b))

    elif style == "dark_professional":
        # Antrasit gradyan
        for y in range(h):
            ratio = y / h
            v = int(35 + ratio * 25)
            draw.line([(0, y), (w, y)], fill=(v, v, v+5))

    elif style == "warm_gray":
        # Sicak gri (resmi/ciddi)
        for y in range(h):
            ratio = y / h
            r = int(80 + ratio * 20)
            g = int(75 + ratio * 20)
            b = int(70 + ratio * 20)
            draw.line([(0, y), (w, y)], fill=(r, g, b))

    elif style == "light_studio":
        # Stüdyo beyazi (klasik CV)
        for y in range(h):
            ratio = y / h
            v = int(230 + ratio * 20)
            draw.line([(0, y), (w, y)], fill=(v, v, v))

    return bg

def add_shadow(img_pil, offset=(8, 8), blur_radius=15, opacity=120):
    """Hafif golge ekle (3D etki)"""
    shadow = Image.new("RGBA", img_pil.size, (0, 0, 0, 0))
    # Sadece alfa kanalini al ve offset uygula
    if img_pil.mode == "RGBA":
        alpha = img_pil.split()[3]
        shadow_layer = Image.new("RGBA", img_pil.size, (0, 0, 0, 0))
        shadow_alpha = Image.new("L", img_pil.size, 0)
        shadow_alpha.paste(alpha, offset)
        shadow_layer.putalpha(shadow_alpha)
        shadow_layer = shadow_layer.filter(ImageFilter.GaussianBlur(blur_radius))
        # Opacity ayarla
        r, g, b, a = shadow_layer.split()
        a = a.point(lambda x: int(x * opacity / 255))
        shadow_layer = Image.merge("RGBA", (r, g, b, a))
        return shadow_layer
    return shadow

def process_cv_photo(input_path, output_dir=None, bg_style="blue_gradient"):
    print(f"\nResim yukleniyor: {input_path}")

    if output_dir is None:
        output_dir = os.path.dirname(input_path)

    # Orijinal yukle
    img_bgr = load_image(input_path)

    # Boyut optimize (cok buyukse kucult)
    h, w = img_bgr.shape[:2]
    max_dim = 1200
    if max(h, w) > max_dim:
        scale = max_dim / max(h, w)
        img_bgr = cv2.resize(img_bgr, (int(w*scale), int(h*scale)), interpolation=cv2.INTER_AREA)
        h, w = img_bgr.shape[:2]

    print(f"Boyut: {w}x{h}")

    # 1. Ten yumusatma
    img_smooth = smooth_skin(img_bgr)

    # 2. AI ile arka plan maskesi
    mask = remove_background_ai(img_smooth)

    # 3. Maskeyi PIL formatina donustur
    img_rgb = cv2.cvtColor(img_smooth, cv2.COLOR_BGR2RGB)
    pil_img = Image.fromarray(img_rgb)

    # Alfa kanali olustur
    alpha_channel = (mask * 255).astype(np.uint8)
    alpha_pil = Image.fromarray(alpha_channel).resize((w, h), Image.LANCZOS)

    # RGBA yap
    pil_rgba = pil_img.convert("RGBA")
    pil_rgba.putalpha(alpha_pil)

    # 4. Kaydet - tum arka plan stilleri icin
    styles = [bg_style] if bg_style != "all" else ["blue_gradient", "dark_professional", "warm_gray", "light_studio"]

    base_name = os.path.splitext(os.path.basename(input_path))[0]

    results = []
    for style in styles:
        print(f"Arka plan uygulaniyor: {style}")

        # Profesyonel arka plan
        bg = create_professional_bg((w, h), style)
        bg_rgba = bg.convert("RGBA")

        # Golge ekle
        shadow = add_shadow(pil_rgba)
        bg_rgba = Image.alpha_composite(bg_rgba, shadow)

        # Kisiyi yapistir
        bg_rgba = Image.alpha_composite(bg_rgba, pil_rgba)

        # Final isleme - hafif keskinlestirme
        final = bg_rgba.convert("RGB")
        final = final.filter(ImageFilter.UnsharpMask(radius=1, percent=80, threshold=3))

        # Kaydet
        out_name = f"{base_name}_cv_{style}.jpg"
        out_path = os.path.join(output_dir, out_name)
        final.save(out_path, "JPEG", quality=95, optimize=True)
        results.append(out_path)
        print(f"  Kaydedildi: {out_path}")

    # Ayrica PNG (seffaf arka plan) kaydet
    png_path = os.path.join(output_dir, f"{base_name}_transparent.png")
    pil_rgba.save(png_path, "PNG")
    print(f"Seffaf PNG kaydedildi: {png_path}")
    results.append(png_path)

    print(f"\nTamamlandi! {len(results)} dosya olusturuldu.")
    for r in results:
        print(f"  -> {r}")

    return results

if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("Kullanim: python cv_photo_editor.py <resim_yolu> [cikti_klasoru] [arka_plan_stili]")
        print("Arka plan stilleri: blue_gradient, dark_professional, warm_gray, light_studio, all")
        print("\nOrnek:")
        print('  python cv_photo_editor.py "C:\\Users\\mboy\\Pictures\\foto.jpg"')
        print('  python cv_photo_editor.py "foto.jpg" "C:\\cikti" all')
        sys.exit(1)

    input_path = sys.argv[1]
    output_dir = sys.argv[2] if len(sys.argv) > 2 else None
    bg_style = sys.argv[3] if len(sys.argv) > 3 else "all"

    process_cv_photo(input_path, output_dir, bg_style)
