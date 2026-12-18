using System;
using System.Collections.Generic;

namespace DrawPhoto
{
    internal static class Strings
    {
        // The column order follows Draw Contest's locale table.
        internal static readonly string[] Codes = { "en", "ru", "es", "it", "de", "ko", "fr" };
        internal static readonly string[] Names = { "English", "Русский", "Español", "Italiano", "Deutsch", "한국어", "Français" };

        internal static int Find(string language)
        {
            return Math.Max(0, Array.IndexOf(Codes, language));
        }

        internal static readonly Dictionary<string, string[]> Rows = new Dictionary<string, string[]> {
            { "Mode", new[] {
                "Repeat",
                "Повтори",
                "Repite",
                "Ripeti",
                "Nachzeichnen",
                "따라 그리기",
                "Reproduire"
            } },
            { "Language", new[] {
                "Language",
                "Язык",
                "Idioma",
                "Lingua",
                "Sprache",
                "언어",
                "Langue"
            } },
            { "Drop", new[] {
                "Drop a photo here",
                "Перетащите фото сюда",
                "Arrastra una foto aquí",
                "Trascina qui una foto",
                "Foto hierher ziehen",
                "사진을 여기에 놓으세요",
                "Déposez une photo ici"
            } },
            { "Choose", new[] {
                "Choose photo",
                "Выбрать фото",
                "Elegir foto",
                "Scegli foto",
                "Foto auswählen",
                "사진 선택",
                "Choisir une photo"
            } },
            { "Title", new[] {
                "Photo for Warcraft III",
                "Фото для Warcraft III",
                "Foto para Warcraft III",
                "Foto per Warcraft III",
                "Foto für Warcraft III",
                "워크래프트 III용 사진",
                "Photo pour Warcraft III"
            } },
            { "Size", new[] {
                "In-game size — 240 × 240 pixels",
                "Размер в игре — 240 × 240 пикселей",
                "Tamaño en el juego — 240 × 240 píxeles",
                "Dimensioni nel gioco — 240 × 240 pixel",
                "Größe im Spiel — 240 × 240 Pixel",
                "게임 내 크기 — 240 × 240픽셀",
                "Taille en jeu — 240 × 240 pixels"
            } },
            { "Save", new[] {
                "Save for the game",
                "Сохранить для игры",
                "Guardar para el juego",
                "Salva per il gioco",
                "Für das Spiel speichern",
                "게임용으로 저장",
                "Enregistrer pour le jeu"
            } },
            { "Initial", new[] {
                "DrawPhoto finds the game folder in Documents automatically.",
                "Программа сама найдёт папку игры в «Документах».",
                "DrawPhoto busca la carpeta del juego en Documentos automáticamente.",
                "DrawPhoto trova la cartella del gioco in Documenti in automatico.",
                "DrawPhoto findet den Spielordner in den Dokumenten automatisch.",
                "문서에서 게임 폴더를 자동으로 찾습니다.",
                "DrawPhoto trouve automatiquement le dossier du jeu dans Documents."
            } },
            { "CodeTitle", new[] {
                "Photo code",
                "Код фотографии",
                "Código de la foto",
                "Codice della foto",
                "Fotocode",
                "사진 코드",
                "Code de la photo"
            } },
            { "Copy", new[] {
                "Copy",
                "Копировать",
                "Copiar",
                "Copia",
                "Kopieren",
                "복사",
                "Copier"
            } },
            { "Instruction", new[] {
                "Paste the code in “Repeat” mode and confirm.",
                "Вставьте код в окне режима «Повтори» и нажмите «Подтвердить».",
                "Pega el código en el modo «Repite» y confirma.",
                "Incolla il codice nella modalità «Ripeti» e conferma.",
                "Füge den Code im Modus „Nachzeichnen“ ein und bestätige ihn.",
                "‘따라 그리기’ 모드에서 코드를 붙여넣고 확인하세요.",
                "Collez le code dans le mode « Reproduire » et confirmez."
            } },
            { "FolderHint", new[] {
                "The folder name matches the photo code.",
                "Имя папки совпадает с кодом фотографии.",
                "La carpeta lleva el código de la foto como nombre.",
                "Il nome della cartella corrisponde al codice della foto.",
                "Der Ordnername entspricht dem Fotocode.",
                "사진 코드가 폴더 이름으로 사용됩니다.",
                "Le nom du dossier correspond au code de la photo."
            } },
            { "Placeholder", new[] {
                "code",
                "код",
                "código",
                "codice",
                "Code",
                "코드",
                "code"
            } },
            { "Privacy", new[] {
                "Processed on this PC. Other players will see the photo when your round starts.",
                "Обработка на этом компьютере. Остальные игроки увидят фото в начале вашего раунда.",
                "La foto se procesa en este equipo. Los demás la verán al empezar tu ronda.",
                "La foto viene elaborata sul tuo PC. Gli altri la vedranno all’inizio del tuo turno.",
                "Die Verarbeitung erfolgt auf diesem PC. Die anderen sehen das Foto zu Beginn deiner Runde.",
                "사진은 이 PC에서 처리됩니다. 내 라운드가 시작되면 다른 플레이어에게 사진이 표시됩니다.",
                "La photo est traitée sur ce PC. Les autres joueurs la verront au début de votre manche."
            } },
            { "Copied", new[] {
                "Code copied. Press Ctrl + V to paste it in the game.",
                "Код скопирован. Вставьте его в игре с помощью Ctrl + V.",
                "Código copiado. Pulsa Ctrl + V para pegarlo en el juego.",
                "Codice copiato. Premi Ctrl + V per incollarlo nel gioco.",
                "Code kopiert. Füge ihn im Spiel mit Strg + V ein.",
                "코드를 복사했습니다. 게임에서 Ctrl + V로 붙여넣으세요.",
                "Code copié. Collez-le dans le jeu avec Ctrl + V."
            } },
            { "ClipboardBusy", new[] {
                "Clipboard busy. Copy the code manually.",
                "Буфер обмена занят. Скопируйте код вручную.",
                "Portapapeles ocupado. Copia el código manualmente.",
                "Appunti occupati. Copia il codice manualmente.",
                "Zwischenablage belegt. Kopiere den Code manuell.",
                "클립보드 사용 중입니다. 코드를 직접 복사하세요.",
                "Presse-papiers occupé. Copiez le code manuellement."
            } },
            { "Pick", new[] {
                "Choose a photo for Draw Contest",
                "Выберите фото для Draw Contest",
                "Elige una foto para Draw Contest",
                "Scegli una foto per Draw Contest",
                "Foto für Draw Contest auswählen",
                "Draw Contest용 사진 선택",
                "Choisissez une photo pour Draw Contest"
            } },
            { "Images", new[] {
                "Images",
                "Изображения",
                "Imágenes",
                "Immagini",
                "Bilder",
                "이미지",
                "Images"
            } },
            { "Loading", new[] {
                "Preparing image…",
                "Подготовка изображения…",
                "Preparando la imagen…",
                "Preparazione dell’immagine…",
                "Bild wird vorbereitet…",
                "이미지 준비 중…",
                "Préparation de l’image…"
            } },
            { "Preview", new[] {
                "Check the 240 × 240 preview. Your original stays unchanged.",
                "Проверьте предпросмотр 240 × 240. Оригинал останется без изменений.",
                "Revisa la vista previa de 240 × 240. El original no cambia.",
                "Controlla l’anteprima 240 × 240. L’originale resta invariato.",
                "Prüfe die Vorschau mit 240 × 240 Pixeln. Das Original bleibt unverändert.",
                "240 × 240 미리보기를 확인하세요. 원본은 변경되지 않습니다.",
                "Vérifiez l’aperçu de 240 × 240 pixels. L’original reste intact."
            } },
            { "Saving", new[] {
                "Saving files for Warcraft III…",
                "Сохранение файлов для Warcraft III…",
                "Guardando archivos para Warcraft III…",
                "Salvataggio dei file per Warcraft III…",
                "Dateien für Warcraft III werden gespeichert…",
                "워크래프트 III 파일 저장 중…",
                "Enregistrement des fichiers pour Warcraft III…"
            } },
            { "Saved", new[] {
                "Ready. Copy the code and launch the game on this PC.",
                "Готово. Скопируйте код и запустите игру на этом компьютере.",
                "Listo. Copia el código e inicia el juego en este equipo.",
                "Fatto. Copia il codice e avvia il gioco su questo PC.",
                "Fertig. Kopiere den Code und starte das Spiel auf diesem PC.",
                "완료했습니다. 코드를 복사하고 이 PC에서 게임을 실행하세요.",
                "Photo enregistrée. Copiez le code et lancez le jeu sur ce PC."
            } },
            { "LoadError", new[] {
                "Cannot open the file. Choose another image.",
                "Не удалось открыть файл. Выберите другое изображение.",
                "No se pudo abrir el archivo. Elige otra imagen.",
                "Impossibile aprire il file. Scegli un’altra immagine.",
                "Datei lässt sich nicht öffnen. Wähle ein anderes Bild.",
                "파일을 열 수 없습니다. 다른 이미지를 선택하세요.",
                "Impossible d’ouvrir le fichier. Choisissez une autre image."
            } },
            { "InvalidImage", new[] {
                "Check the image format and make sure the file is intact.",
                "Проверьте формат и целостность файла.",
                "Comprueba el formato y la integridad del archivo.",
                "Verifica il formato e l’integrità del file.",
                "Prüfe das Bildformat und die Datei auf Schäden.",
                "이미지 형식과 파일 손상 여부를 확인하세요.",
                "Vérifiez le format et l’intégrité du fichier."
            } },
            { "WebP", new[] {
                "WebP requires a Windows codec. Try a PNG or JPEG file.",
                "Для WebP нужен системный кодек Windows. Можно выбрать PNG или JPEG.",
                "WebP requiere un códec de Windows. Prueba con PNG o JPEG.",
                "WebP richiede un codec di Windows. Prova un file PNG o JPEG.",
                "WebP benötigt einen Windows-Codec. Versuche es mit PNG oder JPEG.",
                "WebP에는 Windows 코덱이 필요합니다. PNG 또는 JPEG를 선택하세요.",
                "WebP nécessite un codec Windows. Essayez un fichier PNG ou JPEG."
            } },
            { "SaveError", new[] {
                "Cannot save the photo. Check access to your Documents folder.",
                "Не удалось сохранить фото. Проверьте доступ к папке «Документы».",
                "No se pudo guardar la foto. Comprueba el acceso a Documentos.",
                "Impossibile salvare la foto. Controlla l’accesso a Documenti.",
                "Speichern fehlgeschlagen. Prüfe den Zugriff auf den Dokumente-Ordner.",
                "저장하지 못했습니다. 문서 폴더 접근 권한을 확인하세요.",
                "Enregistrement impossible. Vérifiez l’accès au dossier Documents."
            } },
            { "TooLarge", new[] {
                "Choose a file up to 200 MB.",
                "Выберите файл размером до 200 МБ.",
                "Elige un archivo de hasta 200 MB.",
                "Scegli un file fino a 200 MB.",
                "Wähle eine Datei mit höchstens 200 MB.",
                "200MB 이하의 파일을 선택하세요.",
                "Choisissez un fichier de 200 Mo maximum."
            } },
            { "ResizeError", new[] {
                "Cannot resize this image.",
                "Не удалось изменить размер изображения.",
                "No se pudo cambiar el tamaño de la imagen.",
                "Impossibile ridimensionare l’immagine.",
                "Die Bildgröße konnte nicht geändert werden.",
                "이미지 크기를 조정할 수 없습니다.",
                "Impossible de redimensionner l’image."
            } },
            { "Dimensions", new[] {
                "Check the image size. The limit is 40 megapixels.",
                "Проверьте размер изображения. Максимум — 40 мегапикселей.",
                "Comprueba el tamaño de la imagen. El límite es de 40 megapíxeles.",
                "Verifica le dimensioni dell’immagine. Il limite è di 40 megapixel.",
                "Prüfe die Bildgröße. Maximal 40 Megapixel sind erlaubt.",
                "이미지 크기를 확인하세요. 최대 4,000만 화소까지 지원합니다.",
                "Vérifiez la taille de l’image. La limite est de 40 mégapixels."
            } },
            { "TgaFormat", new[] {
                "Choose a 24-bit or 32-bit TGA file.",
                "Нужен TGA с глубиной цвета 24 или 32 бита.",
                "Elige un TGA de 24 o 32 bits.",
                "Scegli un file TGA a 24 o 32 bit.",
                "Wähle eine TGA-Datei mit 24 oder 32 Bit.",
                "24비트 또는 32비트 TGA 파일을 선택하세요.",
                "Choisissez un fichier TGA de 24 ou 32 bits."
            } },
            { "TgaCorrupt", new[] {
                "The TGA file is damaged.",
                "Повреждённый файл TGA.",
                "El archivo TGA está dañado.",
                "Il file TGA è danneggiato.",
                "Die TGA-Datei ist beschädigt.",
                "TGA 파일이 손상되었습니다.",
                "Le fichier TGA est endommagé."
            } },
            { "NoDocuments", new[] {
                "Windows could not locate the Documents folder.",
                "Windows не удалось найти папку «Документы».",
                "Windows no encontró la carpeta Documentos.",
                "Windows non ha trovato la cartella Documenti.",
                "Windows konnte den Dokumente-Ordner nicht finden.",
                "Windows에서 문서 폴더를 찾지 못했습니다.",
                "Windows n’a pas trouvé le dossier Documents."
            } },
            { "Conflict", new[] {
                "Other data uses this code. Check the folder below.",
                "Код занят другими данными. Проверьте указанную папку.",
                "Otros datos usan este código. Comprueba la siguiente carpeta.",
                "Il codice è già in uso. Controlla la cartella indicata.",
                "Der Code ist bereits belegt. Prüfe den folgenden Ordner.",
                "이 코드는 이미 사용 중입니다. 아래 폴더를 확인하세요.",
                "Ce code est déjà utilisé. Vérifiez le dossier indiqué."
            } },
        };
    }
}
