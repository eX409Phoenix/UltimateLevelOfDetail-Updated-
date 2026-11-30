using System;
using System.Collections.Generic;
using System.Text;
using ColossalFramework.UI;
using ICities;
using UnityEngine;

namespace TrueLodToggler
{
    public static class TrueLodTogglerSettings
    {
        private static readonly Dictionary<string, string[]> Translations = new Dictionary<string, string[]>
        {
            { "Settings", new[] { "Settings", "Paramètres", "Ajustes", "Einstellungen", "Impostazioni" } },
            { "A huge thank you to boformer for creating this essential mod that has enhanced our cities for years.\\n\\nTake full control of the beauty of your horizon and enjoy every detail of your creation!", new[] { "A huge thank you to boformer for creating this essential mod that has enhanced our cities for years.\\n\\nTake full control of the beauty of your horizon and enjoy every detail of your creation!", "Un immense merci à boformer pour la création de ce mod incontournable qui sublime nos villes depuis des années.\\n\\nPrenez le contrôle total sur la beauté de votre horizon et profitez de chaque détail de votre création !", "Muchísimas gracias a boformer por crear este mod imprescindible que lleva años realzando nuestras ciudades.\\n\\nDisfruta del control total sobre la belleza de tu horizonte y de cada detalle de tu creación.", "Ein großes Dankeschön an boformer für die Entwicklung dieser unverzichtbaren Mod, die unsere Städte seit Jahren verschönert.\\n\\nGestalte deinen Horizont ganz nach Wunsch und genieße jedes Detail deiner Stadt!", "Un enorme grazie a boformer per aver creato questa mod indispensabile che da anni rende più belle le nostre città.\\n\\nPrendi il pieno controllo della bellezza del tuo orizzonte e goditi ogni dettaglio della tua creazione!" } },
            { "Display", new[] { "Display", "Affichage", "Visualización", "Anzeige", "Visualizzazione" } },
            { "Transparency", new[] { "Transparency", "Transparence", "Transparencia", "Transparenz", "Trasparenza" } },
            { "Language", new[] { "Language", "Langue", "Idioma", "Sprache", "Lingua" } },
            { "Warnings", new[] { "Warnings", "Avertissements", "Avisos", "Warnungen", "Avvisi" } },
            { "Choose a language. Changes are saved immediately.", new[] { "Choose a language. Changes are saved immediately.", "Choisissez une langue. Le changement est enregistré immédiatement.", "Elige un idioma. El cambio se guarda inmediatamente.", "Wähle eine Sprache. Die Änderung wird sofort gespeichert.", "Scegli una lingua. La modifica viene salvata subito." } },
            { "Current language", new[] { "Current language", "Langue actuelle", "Idioma actual", "Aktuelle Sprache", "Lingua attuale" } },
            { "Language saved. New settings windows will use this language.", new[] { "Language saved. New settings windows will use this language.", "Langue enregistrée. Les prochaines fenêtres du mod utiliseront cette langue.", "Idioma guardado. Las nuevas ventanas del mod usarán este idioma.", "Sprache gespeichert. Neue Mod-Fenster verwenden diese Sprache.", "Lingua salvata. Le nuove finestre delle impostazioni useranno questa lingua." } },
            { "Trees", new[] { "Trees", "Arbres", "Árboles", "Bäume", "Alberi" } },
            { "Props and decals", new[] { "Props and decals", "Props et décalcomanies", "Props y calcomanías", "Props und Aufkleber", "Props e decalcomanie" } },
            { "Buildings", new[] { "Buildings", "Bâtiments", "Edificios", "Gebäude", "Edifici" } },
            { "Networks", new[] { "Networks", "Réseaux", "Redes", "Netzwerke", "Reti" } },
            { "Vehicles", new[] { "Vehicles", "Véhicules", "Vehículos", "Fahrzeuge", "Veicoli" } },
            { "Shadows", new[] { "Shadows", "Ombres", "Sombras", "Schatten", "Ombre" } },
            { "General", new[] { "General", "Général", "General", "Allgemein", "Generale" } },
            { "Maintenance", new[] { "Maintenance", "Maintenance", "Mantenimiento", "Wartung", "Manutenzione" } },
            { "Warning: another LOD Toggler mod is loaded; disable one to avoid competing LOD changes.", new[] { "Warning: another LOD Toggler mod is loaded; disable one to avoid competing LOD changes.", "Attention : un autre mod LOD Toggler est chargé. Désactivez-en un pour éviter les conflits.", "Aviso: hay otro mod LOD Toggler cargado. Desactiva uno para evitar conflictos.", "Warnung: Ein weiterer LOD-Toggler-Mod ist geladen. Deaktiviere einen, um Konflikte zu vermeiden.", "Attenzione: è caricato un altro mod LOD Toggler. Disattivane uno per evitare conflitti." } },
            { "Adaptive Prop Visibility Distance detected. Avoid duplicating prop-distance settings.", new[] { "Adaptive Prop Visibility Distance detected. Avoid duplicating prop-distance settings.", "Adaptive Prop Visibility Distance détecté. Évitez de régler deux fois la distance des props.", "Se detectó Adaptive Prop Visibility Distance. Evita duplicar los ajustes de distancia de los props.", "Adaptive Prop Visibility Distance erkannt. Vermeide doppelte Einstellungen für Prop-Abstände.", "Rilevato Adaptive Prop Visibility Distance. Evita di configurare due volte la distanza dei props." } },
            { "Set your 'Level Of Detail' graphics option to 'Very High' for good results.", new[] { "Set your 'Level Of Detail' graphics option to 'Very High' for good results.", "Réglez l'option graphique « Niveau de détail » sur « Très élevé » pour un résultat optimal.", "Configura la opción gráfica «Nivel de detalle» en «Muy alto» para obtener mejores resultados.", "Stelle die Grafikoption „Detailgrad“ auf „Sehr hoch“, um gute Ergebnisse zu erzielen.", "Per ottenere risultati ottimali, imposta l'opzione grafica 'Livello di dettaglio' su 'Molto alto'." } },
            { "Tree LOD distances above 2500m may cause rendering artifacts and heavy performance costs.", new[] { "Tree LOD distances above 2500m may cause rendering artifacts and heavy performance costs.", "Les distances LOD des arbres supérieures à 2 500 m peuvent causer des artefacts et réduire fortement les performances.", "Las distancias LOD de árboles superiores a 2500 m pueden causar artefactos gráficos y reducir mucho el rendimiento.", "Baum-LOD-Abstände über 2.500 m können Darstellungsfehler und starke Leistungseinbußen verursachen.", "Distanze LOD degli alberi superiori a 2500 m possono causare artefatti grafici e notevoli cali di prestazioni." } },
            { "Tree LOD Distance", new[] { "Tree LOD Distance", "Distance LOD des arbres", "Distancia LOD de árboles", "Baum-LOD-Abstand", "Distanza LOD alberi" } },
            { "Tree LOD Multiplier (%)", new[] { "Tree LOD Multiplier (%)", "Multiplicateur LOD des arbres (%)", "Multiplicador LOD de árboles (%)", "Baum-LOD-Multiplikator (%)", "Moltiplicatore LOD alberi (%)" } },
            { "Prop LOD Distance", new[] { "Prop LOD Distance", "Distance LOD des props", "Distancia LOD de props", "Prop-LOD-Abstand", "Distanza LOD props" } },
            { "Prop LOD Multiplier (%)", new[] { "Prop LOD Multiplier (%)", "Multiplicateur LOD des props (%)", "Multiplicador LOD de props (%)", "Prop-LOD-Multiplikator (%)", "Moltiplicatore LOD props (%)" } },
            { "Decal Prop Fade Distance", new[] { "Decal Prop Fade Distance", "Distance de fondu des décalcomanies", "Distancia de desvanecimiento de calcomanías", "Ausblendabstand für Aufkleber", "Distanza dissolvenza decalcomanie" } },
            { "Decal Fade Multiplier (%)", new[] { "Decal Fade Multiplier (%)", "Multiplicateur de fondu des décalcomanies (%)", "Multiplicador de desvanecimiento de calcomanías (%)", "Ausblendmultiplikator für Aufkleber (%)", "Moltiplicatore dissolvenza decalcomanie (%)" } },
            { "Building LOD Distance", new[] { "Building LOD Distance", "Distance LOD des bâtiments", "Distancia LOD de edificios", "Gebäude-LOD-Abstand", "Distanza LOD edifici" } },
            { "Building LOD Multiplier (%)", new[] { "Building LOD Multiplier (%)", "Multiplicateur LOD des bâtiments (%)", "Multiplicador LOD de edificios (%)", "Gebäude-LOD-Multiplikator (%)", "Moltiplicatore LOD edifici (%)" } },
            { "Network LOD Distance", new[] { "Network LOD Distance", "Distance LOD des réseaux", "Distancia LOD de redes", "Netzwerk-LOD-Abstand", "Distanza LOD reti" } },
            { "Network LOD Multiplier (%)", new[] { "Network LOD Multiplier (%)", "Multiplicateur LOD des réseaux (%)", "Multiplicador LOD de redes (%)", "Netzwerk-LOD-Multiplikator (%)", "Moltiplicatore LOD reti (%)" } },
            { "Vehicle LOD Distance", new[] { "Vehicle LOD Distance", "Distance LOD des véhicules", "Distancia LOD de vehículos", "Fahrzeug-LOD-Abstand", "Distanza LOD veicoli" } },
            { "Vehicle LOD Multiplier (%)", new[] { "Vehicle LOD Multiplier (%)", "Multiplicateur LOD des véhicules (%)", "Multiplicador LOD de vehículos (%)", "Fahrzeug-LOD-Multiplikator (%)", "Moltiplicatore LOD veicoli (%)" } },
            { "Vehicle Render Distance", new[] { "Vehicle Render Distance", "Distance de rendu des véhicules", "Distancia de renderizado de vehículos", "Fahrzeug-Renderabstand", "Distanza di rendering veicoli" } },
            { "Vehicle Render Multiplier (%)", new[] { "Vehicle Render Multiplier (%)", "Multiplicateur de rendu des véhicules (%)", "Multiplicador de renderizado de vehículos (%)", "Fahrzeug-Rendermultiplikator (%)", "Moltiplicatore rendering veicoli (%)" } },
            { "Shadow Distance", new[] { "Shadow Distance", "Distance des ombres", "Distancia de sombras", "Schattenabstand", "Distanza ombre" } },
            { "Shadow Distance Multiplier (%)", new[] { "Shadow Distance Multiplier (%)", "Multiplicateur de distance des ombres (%)", "Multiplicador de distancia de sombras (%)", "Schattenabstands-Multiplikator (%)", "Moltiplicatore distanza ombre (%)" } },
            { "Disable on startup", new[] { "Disable on startup", "Désactiver au démarrage", "Desactivar al iniciar", "Beim Start deaktivieren", "Disattiva all'avvio" } },
            { "Display current mode on Free Camera button", new[] { "Display current mode on Free Camera button", "Afficher le mode actuel sur le bouton Caméra libre", "Mostrar el modo actual en el botón de cámara libre", "Aktuellen Modus auf der Freie-Kamera-Schaltfläche anzeigen", "Mostra la modalità attuale sul pulsante Telecamera libera" } },
            { "Transparency LODs Fix", new[] { "Transparency LODs Fix", "Correction des LOD transparents", "Corrección de LOD transparentes", "Transparente-LOD-Korrektur", "Correzione LOD trasparenti" } },
            { "Transparent assets stay in full detail up to the configured prop or building distance; this may affect performance.", new[] { "Transparent assets stay in full detail up to the configured prop or building distance; this may affect performance.", "Les objets transparents restent en détail complet jusqu'à la distance définie pour les props ou les bâtiments ; cela peut réduire les performances.", "Los elementos transparentes mantienen el detalle completo hasta la distancia configurada para props o edificios; esto puede afectar al rendimiento.", "Transparente Objekte bleiben bis zur eingestellten Prop- oder Gebäudedistanz vollständig detailliert; dies kann die Leistung beeinträchtigen.", "Gli oggetti trasparenti mantengono il dettaglio completo fino alla distanza impostata per props o edifici; ciò può ridurre le prestazioni." } },
            { "Default maximum visibility distance", new[] { "Default maximum visibility distance", "Distance de visibilité maximale par défaut", "Distancia máxima de visibilidad predeterminada", "Standardmäßige maximale Sichtweite", "Distanza massima di visibilità predefinita" } },
            { "Minimum visibility distance", new[] { "Minimum visibility distance", "Distance de visibilité minimale", "Distancia mínima de visibilidad", "Mindest-Sichtweite", "Distanza minima di visibilità" } },
            { "LOD transition distance", new[] { "LOD transition distance", "Distance de transition des LOD", "Distancia de transición de LOD", "LOD-Übergangsdistanz", "Distanza di transizione LOD" } },
            { "Distance multiplier", new[] { "Distance multiplier", "Multiplicateur de distance", "Multiplicador de distancia", "Entfernungsmultiplikator", "Moltiplicatore della distanza" } },
            { "Restore transparency defaults", new[] { "Restore transparency defaults", "Rétablir les valeurs par défaut", "Restablecer valores predeterminados", "Transparenz-Standardwerte wiederherstellen", "Ripristina i valori predefiniti" } },
            { "Restore category defaults", new[] { "Restore category defaults", "Rétablir les valeurs par défaut", "Restablecer valores predeterminados", "Kategorie-Standardwerte wiederherstellen", "Ripristina i valori predefiniti della categoria" } },
            { "Attention: Settings that are too high can reduce performance. Adjust them to suit your hardware.", new[] { "Attention: Settings that are too high can reduce performance.\nAdjust them to suit your hardware.", "Attention : des réglages trop élevés peuvent réduire les performances.\nAdaptez-les selon votre configuration matérielle.", "Atención: unos ajustes demasiado altos pueden reducir el rendimiento.\nAdáptalos a tu equipo.", "Achtung: Zu hohe Einstellungen können die Leistung beeinträchtigen.\nPasse sie an deine Hardware an.", "Attenzione: impostazioni troppo elevate possono ridurre le prestazioni.\nAdattale al tuo hardware." } },
            { "Settings backup", new[] { "Settings backup", "Sauvegarde des paramètres", "Copia de seguridad de ajustes", "Einstellungssicherung", "Backup delle impostazioni" } },
            { "Save settings backup", new[] { "Save settings backup", "Sauvegarder les paramètres", "Guardar copia de los ajustes", "Einstellungen sichern", "Salva backup delle impostazioni" } },
            { "Restore saved settings", new[] { "Restore saved settings", "Restaurer les paramètres sauvegardés", "Restaurar los ajustes guardados", "Gesicherte Einstellungen wiederherstellen", "Ripristina le impostazioni salvate" } },
            { "Settings backup saved successfully.", new[] { "Settings backup saved successfully.", "Sauvegarde des paramètres créée avec succès.", "La copia de seguridad se guardó correctamente.", "Einstellungen wurden erfolgreich gesichert.", "Backup delle impostazioni salvato correttamente." } },
            { "Could not save settings backup: ", new[] { "Could not save settings backup: ", "Impossible de sauvegarder les paramètres : ", "No se pudo guardar la copia de seguridad: ", "Einstellungen konnten nicht gesichert werden: ", "Impossibile salvare il backup delle impostazioni: " } },
            { "Saved settings restored and applied.", new[] { "Saved settings restored and applied.", "Paramètres restaurés et appliqués.", "Ajustes restaurados y aplicados.", "Gesicherte Einstellungen wiederhergestellt und angewendet.", "Impostazioni ripristinate e applicate." } },
            { "Could not restore settings backup: ", new[] { "Could not restore settings backup: ", "Impossible de restaurer la sauvegarde : ", "No se pudo restaurar la copia de seguridad: ", "Sicherung konnte nicht wiederhergestellt werden: ", "Impossibile ripristinare il backup delle impostazioni: " } },
            { "Reset all settings to defaults", new[] { "Reset all settings to defaults", "Rétablir tous les paramètres par défaut", "Restablecer todos los ajustes predeterminados", "Alle Einstellungen zurücksetzen", "Ripristina tutte le impostazioni predefinite" } },
            { "Reapply current settings", new[] { "Reapply current settings", "Réappliquer les paramètres actuels", "Volver a aplicar los ajustes actuales", "Aktuelle Einstellungen erneut anwenden", "Applica nuovamente le impostazioni attuali" } },
            { "Return to normal LOD mode", new[] { "Return to normal LOD mode", "Revenir au mode LOD normal", "Volver al modo LOD normal", "Zum normalen LOD-Modus zurückkehren", "Torna alla modalità LOD normale" } },
            { "On", new[] { "On", "Activé", "Activado", "Ein", "Attivato" } },
            { "Off", new[] { "Off", "Désactivé", "Desactivado", "Aus", "Disattivato" } }
        };

        private static readonly Dictionary<string, string[]> AdditionalTranslations = new Dictionary<string, string[]>
        {
            { "Language", new[] { "语言", "Язык", "שפה", "言語", "اللغة" } },
            { "Warnings", new[] { "警告", "Предупреждения", "אזהרות", "警告", "تحذيرات" } },
            { "Choose a language. Changes are saved immediately.", new[] { "选择语言。更改会立即保存。", "Выберите язык. Изменения сохраняются сразу.", "בחר שפה. השינויים נשמרים מיד.", "言語を選択してください。変更はすぐに保存されます。", "اختر لغة. تُحفظ التغييرات فورًا." } },
            { "Current language", new[] { "当前语言", "Текущий язык", "השפה הנוכחית", "現在の言語", "اللغة الحالية" } },
            { "Language saved. New settings windows will use this language.", new[] { "语言已保存。新打开的设置窗口将使用此语言。", "Язык сохранён. Новые окна настроек будут использовать этот язык.", "השפה נשמרה. חלונות הגדרות חדשים יוצגו בשפה זו.", "言語を保存しました。新しい設定ウィンドウに適用されます。", "تم حفظ اللغة. ستستخدم نوافذ الإعدادات الجديدة هذه اللغة." } },
            { "Settings", new[] { "设置", "Настройки", "הגדרות", "設定", "الإعدادات" } },
            { "A huge thank you to boformer for creating this essential mod that has enhanced our cities for years.\\n\\nTake full control of the beauty of your horizon and enjoy every detail of your creation!", new[] { "衷心感谢 boformer 创作了这款不可或缺的模组，多年来一直让我们的城市更加美丽。\\n\\n尽情掌控天际线的美感，享受您作品中的每一个细节！", "Огромное спасибо boformer за создание незаменимого мода, который уже много лет украшает наши города.\\n\\nПолностью управляйте красотой своего горизонта и наслаждайтесь каждой деталью своего города!", "תודה ענקית ל-boformer על יצירת המוד החשוב הזה, שמייפה את הערים שלנו כבר שנים.\\n\\nקחו שליטה מלאה על יופי האופק שלכם ותיהנו מכל פרט ביצירה שלכם!", "長年にわたり街を美しく彩ってきた欠かせないMODを制作したboformerに、心から感謝します。\\n\\n街並みの美しさを思いのままに調整し、自分の街の細部までお楽しみください！", "نتوجه بجزيل الشكر إلى boformer على إنشاء هذا التعديل الأساسي الذي يضفي الجمال على مدننا منذ سنوات.\\n\\nتحكم بجمال أفق مدينتك واستمتع بكل تفاصيل تصميمك!" } },
            { "Display", new[] { "显示", "Отображение", "תצוגה", "表示", "العرض" } },
            { "Transparency", new[] { "透明度", "Прозрачность", "שקיפות", "透明度", "الشفافية" } },
            { "Transparency LODs Fix", new[] { "透明 LOD 修复", "Исправление прозрачных LOD", "תיקון LOD לשקיפות", "透明LOD修正", "Correzione LOD trasparenti" } },
            { "Transparent assets stay in full detail up to the configured prop or building distance; this may affect performance.", new[] { "透明资产将在已设置的道具或建筑距离内保持完整细节；这可能影响性能。", "Прозрачные объекты сохраняют полную детализацию до заданной дальности объектов или зданий; это может снизить производительность.", "נכסים שקופים יישארו בפרטים מלאים עד למרחק האביזרים או המבנים שהוגדר; הדבר עלול להשפיע על הביצועים.", "透明アセットは設定した小物または建物の距離まで完全なディテールで表示されます。パフォーマンスに影響する場合があります。", "Gli elementi trasparenti mantengono tutti i dettagli fino alla distanza impostata per props o edifici; ciò può influire sulle prestazioni." } },
            { "Default maximum visibility distance", new[] { "默认最大可见距离", "Максимальная видимость по умолчанию", "מרחק נראות מרבי כברירת מחדל", "既定の最大表示距離", "Distanza massima visibile predefinita" } },
            { "Minimum visibility distance", new[] { "最小可见距离", "Минимальная дальность видимости", "מרחק נראות מינימלי", "最小表示距離", "Distanza minima visibile" } },
            { "LOD transition distance", new[] { "LOD 过渡距离", "Дальность перехода LOD", "מרחק מעבר LOD", "LOD切り替え距離", "Distanza transizione LOD" } },
            { "Distance multiplier", new[] { "距离倍率", "Множитель дальности", "מכפיל מרחק", "距離倍率", "Moltiplicatore distanza" } },
            { "Restore transparency defaults", new[] { "恢复透明度默认值", "Сбросить параметры прозрачности", "שחזור ברירות המחדל של השקיפות", "透明度の既定値に戻す", "Ripristina valori predefiniti trasparenza" } },
            { "Restore category defaults", new[] { "恢复此类别的默认值", "Восстановить настройки категории по умолчанию", "שחזור ברירות המחדל של הקטגוריה", "カテゴリーの既定値に戻す", "Ripristina i valori predefiniti della categoria" } },
            { "Attention: Settings that are too high can reduce performance. Adjust them to suit your hardware.", new[] { "注意：设置过高可能会降低性能。\n请根据您的硬件配置进行调整。", "Внимание: слишком высокие значения могут снизить производительность.\nНастройте их с учетом возможностей вашего оборудования.", "שימו לב: הגדרות גבוהות מדי עלולות לפגוע בביצועים.\nהתאימו אותן לחומרה שלכם.", "注意：設定を高くしすぎるとパフォーマンスが低下する場合があります。\nお使いのハードウェアに合わせて調整してください。", "تنبيه: قد تؤدي الإعدادات المرتفعة جدًا إلى تقليل الأداء.\nاضبطها بما يتناسب مع إمكانات جهازك." } },
            { "Trees", new[] { "树木", "Деревья", "עצים", "樹木", "الأشجار" } },
            { "Props and decals", new[] { "道具和贴花", "Объекты и декали", "אביזרים ומדבקות", "小物とデカール", "المجسمات والملصقات" } },
            { "Buildings", new[] { "建筑", "Здания", "מבנים", "建物", "المباني" } },
            { "Networks", new[] { "网络", "Сети", "רשתות", "ネットワーク", "الشبكات" } },
            { "Vehicles", new[] { "车辆", "Транспорт", "כלי רכב", "車両", "المركبات" } },
            { "Shadows", new[] { "阴影", "Тени", "צללים", "影", "الظلال" } },
            { "General", new[] { "常规", "Общие", "כללי", "一般", "عام" } },
            { "Maintenance", new[] { "维护", "Обслуживание", "תחזוקה", "メンテナンス", "الصيانة" } },
            { "Warning: another LOD Toggler mod is loaded; disable one to avoid competing LOD changes.", new[] { "检测到另一个 LOD Toggler 模组；请禁用其中一个，以免设置冲突。", "Обнаружен ещё один мод LOD Toggler. Отключите один из них, чтобы избежать конфликтов.", "זוהה מוד נוסף לשינוי LOD. יש להשבית אחד מהם כדי למנוע התנגשויות.", "別のLOD Toggler MODが読み込まれています。設定の競合を避けるため、どちらかを無効にしてください。", "تم اكتشاف تعديل آخر للتحكم في LOD؛ عطّل أحدهما لتجنب تعارض الإعدادات." } },
            { "Adaptive Prop Visibility Distance detected. Avoid duplicating prop-distance settings.", new[] { "检测到 Adaptive Prop Visibility Distance。请避免重复设置道具距离。", "Обнаружен Adaptive Prop Visibility Distance. Не дублируйте настройки дальности объектов.", "זוהה Adaptive Prop Visibility Distance. מומלץ לא להגדיר את מרחק האביזרים פעמיים.", "Adaptive Prop Visibility Distanceを検出しました。小物の表示距離を重複して設定しないでください。", "تم اكتشاف Adaptive Prop Visibility Distance. تجنب تكرار إعدادات مسافة المجسمات." } },
            { "Set your 'Level Of Detail' graphics option to 'Very High' for good results.", new[] { "为获得良好效果，请将图形设置中的“细节层次”设为“非常高”。", "Для лучшего результата установите параметр графики «Уровень детализации» на «Очень высокий».", "לקבלת תוצאות טובות, הגדר את איכות הגרפיקה „רמת פירוט” ל„גבוהה מאוד”.", "効果を高めるには、グラフィック設定の「詳細レベル」を「非常に高い」にしてください。", "للحصول على نتائج جيدة، اضبط خيار الرسومات «مستوى التفاصيل» على «مرتفع جدًا»." } },
            { "Tree LOD distances above 2500m may cause rendering artifacts and heavy performance costs.", new[] { "树木 LOD 距离超过 2500 米可能导致渲染异常并严重影响性能。", "Дальность LOD деревьев свыше 2500 м может вызывать артефакты и заметно снижать производительность.", "מרחק LOD של עצים מעל 2500 מטר עלול לגרום להפרעות בתצוגה ולפגיעה משמעותית בביצועים.", "樹木のLOD距離を2500m以上にすると、描画の乱れや大幅な性能低下が発生する場合があります。", "قد يؤدي ضبط مسافة LOD للأشجار فوق 2500 متر إلى تشوهات رسومية وانخفاض كبير في الأداء." } },
            { "Tree LOD Distance", new[] { "树木 LOD 距离", "Дальность LOD деревьев", "מרחק LOD של עצים", "樹木LOD距離", "مسافة LOD للأشجار" } },
            { "Tree LOD Multiplier (%)", new[] { "树木 LOD 倍率 (%)", "Множитель LOD деревьев (%)", "מכפיל LOD של עצים (%)", "樹木LOD倍率 (%)", "مضاعف LOD للأشجار (%)" } },
            { "Prop LOD Distance", new[] { "道具 LOD 距离", "Дальность LOD объектов", "מרחק LOD של אביזרים", "小物LOD距離", "مسافة LOD للمجسمات" } },
            { "Prop LOD Multiplier (%)", new[] { "道具 LOD 倍率 (%)", "Множитель LOD объектов (%)", "מכפיל LOD של אביזרים (%)", "小物LOD倍率 (%)", "مضاعف LOD للمجسمات (%)" } },
            { "Decal Prop Fade Distance", new[] { "贴花道具淡出距离", "Дальность исчезновения декалей", "מרחק דעיכה של מדבקות", "デカールのフェード距離", "مسافة تلاشي الملصقات" } },
            { "Decal Fade Multiplier (%)", new[] { "贴花淡出倍率 (%)", "Множитель затухания декалей (%)", "מכפיל דעיכת מדבקות (%)", "デカールのフェード倍率 (%)", "مضاعف تلاشي الملصقات (%)" } },
            { "Building LOD Distance", new[] { "建筑 LOD 距离", "Дальность LOD зданий", "מרחק LOD של מבנים", "建物LOD距離", "مسافة LOD للمباني" } },
            { "Building LOD Multiplier (%)", new[] { "建筑 LOD 倍率 (%)", "Множитель LOD зданий (%)", "מכפיל LOD של מבנים (%)", "建物LOD倍率 (%)", "مضاعف LOD للمباني (%)" } },
            { "Network LOD Distance", new[] { "网络 LOD 距离", "Дальность LOD сетей", "מרחק LOD של רשתות", "ネットワークLOD距離", "مسافة LOD للشبكات" } },
            { "Network LOD Multiplier (%)", new[] { "网络 LOD 倍率 (%)", "Множитель LOD сетей (%)", "מכפיל LOD של רשתות (%)", "ネットワークLOD倍率 (%)", "مضاعف LOD للشبكات (%)" } },
            { "Vehicle LOD Distance", new[] { "车辆 LOD 距离", "Дальность LOD транспорта", "מרחק LOD של כלי רכב", "車両LOD距離", "مسافة LOD للمركبات" } },
            { "Vehicle LOD Multiplier (%)", new[] { "车辆 LOD 倍率 (%)", "Множитель LOD транспорта (%)", "מכפיל LOD של כלי רכב (%)", "車両LOD倍率 (%)", "مضاعف LOD للمركبات (%)" } },
            { "Vehicle Render Distance", new[] { "车辆渲染距离", "Дальность отображения транспорта", "מרחק רינדור של כלי רכב", "車両の描画距離", "مسافة عرض المركبات" } },
            { "Vehicle Render Multiplier (%)", new[] { "车辆渲染倍率 (%)", "Множитель дальности отображения транспорта (%)", "מכפיל מרחק הרינדור של כלי רכב (%)", "車両の描画距離倍率 (%)", "مضاعف مسافة عرض المركبات (%)" } },
            { "Shadow Distance", new[] { "阴影距离", "Дальность теней", "מרחק צללים", "影の距離", "مسافة الظلال" } },
            { "Shadow Distance Multiplier (%)", new[] { "阴影距离倍率 (%)", "Множитель дальности теней (%)", "מכפיל מרחק הצללים (%)", "影の距離倍率 (%)", "مضاعف مسافة الظلال (%)" } },
            { "Disable on startup", new[] { "启动时禁用", "Отключать при запуске", "השבתה בעת הפעלה", "起動時に無効化", "تعطيل عند بدء التشغيل" } },
            { "Display current mode on Free Camera button", new[] { "在自由相机按钮上显示当前模式", "Показывать текущий режим на кнопке свободной камеры", "הצגת המצב הנוכחי על כפתור המצלמה החופשית", "フリーカメラボタンに現在のモードを表示", "عرض الوضع الحالي على زر الكاميرا الحرة" } },
            { "Settings backup", new[] { "设置备份", "Резервная копия настроек", "גיבוי הגדרות", "設定のバックアップ", "نسخة احتياطية للإعدادات" } },
            { "Save settings backup", new[] { "备份设置", "Сохранить резервную копию настроек", "שמירת גיבוי הגדרות", "設定をバックアップ", "حفظ نسخة احتياطية للإعدادات" } },
            { "Restore saved settings", new[] { "恢复已保存的设置", "Восстановить сохранённые настройки", "שחזור הגדרות שמורות", "保存した設定を復元", "استعادة الإعدادات المحفوظة" } },
            { "Settings backup saved successfully.", new[] { "设置备份已成功保存。", "Резервная копия настроек успешно сохранена.", "גיבוי ההגדרות נשמר בהצלחה.", "設定のバックアップを保存しました。", "تم حفظ النسخة الاحتياطية للإعدادات بنجاح." } },
            { "Could not save settings backup: ", new[] { "无法保存设置备份：", "Не удалось сохранить резервную копию настроек: ", "לא ניתן לשמור את גיבוי ההגדרות: ", "設定のバックアップを保存できませんでした: ", "تعذر حفظ النسخة الاحتياطية للإعدادات: " } },
            { "Saved settings restored and applied.", new[] { "已恢复并应用保存的设置。", "Сохранённые настройки восстановлены и применены.", "ההגדרות השמורות שוחזרו והוחלו.", "保存した設定を復元して適用しました。", "تمت استعادة الإعدادات المحفوظة وتطبيقها." } },
            { "Could not restore settings backup: ", new[] { "无法恢复设置备份：", "Не удалось восстановить резервную копию настроек: ", "לא ניתן לשחזר את גיבוי ההגדרות: ", "設定のバックアップを復元できませんでした: ", "تعذر استعادة النسخة الاحتياطية للإعدادات: " } },
            { "Reset all settings to defaults", new[] { "将所有设置重置为默认值", "Сбросить все настройки по умолчанию", "איפוס כל ההגדרות לברירת המחדל", "すべての設定を初期値に戻す", "إعادة ضبط جميع الإعدادات إلى الافتراضية" } },
            { "Reapply current settings", new[] { "重新应用当前设置", "Повторно применить текущие настройки", "החלת ההגדרות הנוכחיות מחדש", "現在の設定を再適用", "إعادة تطبيق الإعدادات الحالية" } },
            { "Return to normal LOD mode", new[] { "恢复正常 LOD 模式", "Вернуться к обычному режиму LOD", "חזרה למצב LOD רגיל", "通常のLODモードに戻す", "العودة إلى وضع LOD العادي" } },
            { "On", new[] { "开", "Вкл.", "פעיל", "オン", "تشغيل" } },
            { "Off", new[] { "关", "Выкл.", "כבוי", "オフ", "إيقاف" } }
        };

        private static readonly Dictionary<string, string[]> ExtendedTranslations = new Dictionary<string, string[]>
        {
            { "Settings", new[] { "설정", "Configurações", "Instellingen", "Indstillinger", "Innstillinger", "Ustawienia", "Asetukset", "Inställningar" } },
            { "A huge thank you to boformer for creating this essential mod that has enhanced our cities for years.\\n\\nTake full control of the beauty of your horizon and enjoy every detail of your creation!", new[] { "수년간 우리 도시를 아름답게 꾸며 준 필수 모드를 만들어 주신 boformer께 진심으로 감사드립니다.\\n\\n도시의 지평선이 지닌 아름다움을 마음껏 조정하고, 여러분의 작품을 이루는 모든 디테일을 즐겨 보세요!", "Um enorme agradecimento a boformer por criar este mod indispensável, que há anos embeleza nossas cidades.\\n\\nAssuma o controle total da beleza do seu horizonte e aproveite cada detalhe da sua criação!", "Heel veel dank aan boformer voor het maken van deze onmisbare mod, die onze steden al jaren mooier maakt.\\n\\nBepaal zelf de schoonheid van uw horizon en geniet van elk detail van uw creatie!", "En stor tak til boformer for at skabe dette uundværlige mod, som har forskønnet vores byer i årevis.\\n\\nTag fuld kontrol over din horisonts skønhed, og nyd hver eneste detalje i din by!", "En stor takk til boformer for å ha laget denne uunnværlige modden, som har gjort byene våre vakrere i årevis.\\n\\nTa full kontroll over horisontens skjønnhet, og nyt hver eneste detalj i byen din!", "Ogromne podziękowania dla boformer za stworzenie tego niezastąpionego moda, który od lat upiększa nasze miasta.\\n\\nPrzejmij pełną kontrolę nad pięknem swojego horyzontu i ciesz się każdym szczegółem swojego miasta!", "Suuri kiitos boformerille tämän korvaamattoman modin luomisesta. Se on tehnyt kaupungeistamme kauniimpia jo vuosien ajan.\\n\\nHallitse horisonttisi kauneutta ja nauti luomuksesi jokaisesta yksityiskohdasta!", "Ett stort tack till boformer för att ha skapat denna oumbärliga mod, som har förskönat våra städer i många år.\\n\\nTa full kontroll över horisontens skönhet och njut av varje detalj i din stad!" } },
            { "Display", new[] { "화면", "Exibição", "Weergave", "Visning", "Visning", "Wyświetlanie", "Näyttö", "Visning" } },
            { "Transparency", new[] { "투명도", "Transparência", "Transparantie", "Gennemsigtighed", "Gjennomsiktighet", "Przezroczystość", "Läpinäkyvyys", "Transparens" } },
            { "Language", new[] { "언어", "Idioma", "Taal", "Sprog", "Språk", "Język", "Kieli", "Språk" } },
            { "Warnings", new[] { "경고", "Avisos", "Waarschuwingen", "Advarsler", "Advarsler", "Ostrzeżenia", "Varoitukset", "Varningar" } },
            { "Choose a language. Changes are saved immediately.", new[] { "언어를 선택하세요. 변경 사항은 즉시 저장됩니다.", "Escolha um idioma. As alterações são salvas imediatamente.", "Kies een taal. Wijzigingen worden direct opgeslagen.", "Vælg et sprog. Ændringer gemmes med det samme.", "Velg et språk. Endringer lagres umiddelbart.", "Wybierz język. Zmiany są zapisywane natychmiast.", "Valitse kieli. Muutokset tallennetaan heti.", "Välj språk. Ändringar sparas direkt." } },
            { "Current language", new[] { "현재 언어", "Idioma atual", "Huidige taal", "Nuværende sprog", "Gjeldende språk", "Bieżący język", "Nykyinen kieli", "Aktuellt språk" } },
            { "Language saved. New settings windows will use this language.", new[] { "언어가 저장되었습니다. 새 설정 창부터 이 언어가 적용됩니다.", "Idioma salvo. As novas janelas de configurações usarão este idioma.", "Taal opgeslagen. Nieuwe instellingenvensters gebruiken deze taal.", "Sprog gemt. Nye indstillingsvinduer bruger dette sprog.", "Språk lagret. Nye innstillingsvinduer bruker dette språket.", "Język zapisany. Nowe okna ustawień będą używać tego języka.", "Kieli tallennettu. Uudet asetusikkunat käyttävät tätä kieltä.", "Språket har sparats. Nya inställningsfönster använder det här språket." } },
            { "Trees", new[] { "나무", "Árvores", "Bomen", "Træer", "Trær", "Drzewa", "Puut", "Träd" } },
            { "Props and decals", new[] { "소품 및 데칼", "Objetos e decalques", "Props en decals", "Objekter og skilte", "Props og dekaler", "Obiekty i kalkomanie", "Esineet ja tarrat", "Föremål och dekaler" } },
            { "Buildings", new[] { "건물", "Edifícios", "Gebouwen", "Bygninger", "Bygninger", "Budynki", "Rakennukset", "Byggnader" } },
            { "Networks", new[] { "네트워크", "Redes", "Netwerken", "Netværk", "Nettverk", "Sieci", "Verkot", "Nätverk" } },
            { "Vehicles", new[] { "차량", "Veículos", "Voertuigen", "Køretøjer", "Kjøretøy", "Pojazdy", "Ajoneuvot", "Fordon" } },
            { "Shadows", new[] { "그림자", "Sombras", "Schaduwen", "Skygger", "Skygger", "Cienie", "Varjot", "Skuggor" } },
            { "General", new[] { "일반", "Geral", "Algemeen", "Generelt", "Generelt", "Ogólne", "Yleiset", "Allmänt" } },
            { "Maintenance", new[] { "유지 관리", "Manutenção", "Onderhoud", "Vedligeholdelse", "Vedlikehold", "Konserwacja", "Ylläpito", "Underhåll" } },
            { "Warning: another LOD Toggler mod is loaded; disable one to avoid competing LOD changes.", new[] { "다른 LOD Toggler 모드가 로드되었습니다. 충돌을 방지하려면 하나를 비활성화하세요.", "Outro mod LOD Toggler está carregado. Desative um deles para evitar alterações conflitantes.", "Er is nog een LOD Toggler-mod geladen. Schakel er een uit om conflicterende wijzigingen te voorkomen.", "Et andet LOD Toggler-mod er indlæst. Deaktiver et af dem for at undgå modstridende ændringer.", "En annen LOD Toggler-mod er lastet inn. Deaktiver én av dem for å unngå motstridende endringer.", "Załadowano inny mod LOD Toggler. Wyłącz jeden z nich, aby uniknąć konfliktów.", "Toinen LOD Toggler -modi on ladattu. Poista toinen käytöstä ristiriitojen välttämiseksi.", "En annan LOD Toggler-mod har lästs in. Inaktivera en av dem för att undvika motstridiga ändringar." } },
            { "Adaptive Prop Visibility Distance detected. Avoid duplicating prop-distance settings.", new[] { "Adaptive Prop Visibility Distance가 감지되었습니다. 소품 거리 설정을 중복하지 마세요.", "Adaptive Prop Visibility Distance detectado. Evite duplicar as configurações de distância dos objetos.", "Adaptive Prop Visibility Distance gedetecteerd. Stel de afstand voor props niet dubbel in.", "Adaptive Prop Visibility Distance fundet. Undgå at indstille objekt-afstand flere steder.", "Adaptive Prop Visibility Distance oppdaget. Unngå å konfigurere objektavstanden flere ganger.", "Wykryto Adaptive Prop Visibility Distance. Nie dubluj ustawień odległości obiektów.", "Adaptive Prop Visibility Distance havaittu. Älä määritä kohteiden etäisyyttä kahteen kertaan.", "Adaptive Prop Visibility Distance upptäcktes. Undvik att ställa in föremålsavståndet flera gånger." } },
            { "Set your 'Level Of Detail' graphics option to 'Very High' for good results.", new[] { "좋은 결과를 얻으려면 그래픽의 디테일 수준을 매우 높음으로 설정하세요.", "Para obter bons resultados, defina o nível de detalhe gráfico como Muito alto.", "Stel de grafische optie Detailniveau in op Zeer hoog voor het beste resultaat.", "Indstil grafikindstillingen Detaljegrad til Meget høj for at få gode resultater.", "Sett grafikkvaliteten Detaljnivå til Svært høyt for best resultat.", "Aby uzyskać dobre rezultaty, ustaw poziom szczegółowości grafiki na Bardzo wysoki.", "Saat parhaan tuloksen asettamalla grafiikan yksityiskohtatason arvoon Erittäin korkea.", "Ställ in grafikens detaljnivå på Mycket hög för bästa resultat." } },
            { "Tree LOD distances above 2500m may cause rendering artifacts and heavy performance costs.", new[] { "나무 LOD 거리를 2500m보다 높게 설정하면 렌더링 오류와 심각한 성능 저하가 발생할 수 있습니다.", "Distâncias de LOD de árvores acima de 2500 m podem causar artefatos gráficos e grande perda de desempenho.", "Boom-LOD-afstanden boven 2500 m kunnen beeldfouten en aanzienlijke prestatievermindering veroorzaken.", "Træers LOD-afstand over 2500 m kan give grafikfejl og markant nedsat ydeevne.", "LOD-avstander for trær over 2500 m kan føre til grafiske feil og betydelig redusert ytelse.", "Odległości LOD drzew powyżej 2500 m mogą powodować artefakty graficzne i znaczny spadek wydajności.", "Puiden yli 2500 metrin LOD-etäisyys voi aiheuttaa grafiikkavirheitä ja heikentää suorituskykyä huomattavasti.", "Trädens LOD-avstånd över 2500 m kan orsaka grafikfel och kraftigt försämra prestandan." } },
            { "Tree LOD Distance", new[] { "나무 LOD 거리", "Distância de LOD das árvores", "Boom-LOD-afstand", "Træers LOD-afstand", "LOD-avstand for trær", "Odległość LOD drzew", "Puiden LOD-etäisyys", "Trädens LOD-avstånd" } },
            { "Tree LOD Multiplier (%)", new[] { "나무 LOD 배율 (%)", "Multiplicador de LOD das árvores (%)", "Boom-LOD-factor (%)", "Træers LOD-multiplikator (%)", "LOD-multiplikator for trær (%)", "Mnożnik LOD drzew (%)", "Puiden LOD-kerroin (%)", "Trädens LOD-multiplikator (%)" } },
            { "Prop LOD Distance", new[] { "소품 LOD 거리", "Distância de LOD dos objetos", "Prop-LOD-afstand", "Objekters LOD-afstand", "LOD-avstand for props", "Odległość LOD obiektów", "Esineiden LOD-etäisyys", "Föremålens LOD-avstånd" } },
            { "Prop LOD Multiplier (%)", new[] { "소품 LOD 배율 (%)", "Multiplicador de LOD dos objetos (%)", "Prop-LOD-factor (%)", "Objekters LOD-multiplikator (%)", "LOD-multiplikator for props (%)", "Mnożnik LOD obiektów (%)", "Esineiden LOD-kerroin (%)", "Föremålens LOD-multiplikator (%)" } },
            { "Decal Prop Fade Distance", new[] { "데칼 소품 페이드 거리", "Distância de desaparecimento dos decalques", "Vervagingsafstand van decals", "Skiltes udtoningsafstand", "Falmeavstand for dekaler", "Odległość zanikania kalkomanii", "Tarrakohteiden häivytysetäisyys", "Dekalernas toningsavstånd" } },
            { "Decal Fade Multiplier (%)", new[] { "데칼 페이드 배율 (%)", "Multiplicador de desaparecimento dos decalques (%)", "Vervagingsfactor van decals (%)", "Skiltenes udtoningsmultiplikator (%)", "Falmefaktor for dekaler (%)", "Mnożnik zanikania kalkomanii (%)", "Tarrojen häivytyskerroin (%)", "Dekalernas toningsmultiplikator (%)" } },
            { "Building LOD Distance", new[] { "건물 LOD 거리", "Distância de LOD dos edifícios", "Gebouw-LOD-afstand", "Bygningers LOD-afstand", "LOD-avstand for bygninger", "Odległość LOD budynków", "Rakennusten LOD-etäisyys", "Byggnaders LOD-avstånd" } },
            { "Building LOD Multiplier (%)", new[] { "건물 LOD 배율 (%)", "Multiplicador de LOD dos edifícios (%)", "Gebouw-LOD-factor (%)", "Bygningers LOD-multiplikator (%)", "LOD-multiplikator for bygninger (%)", "Mnożnik LOD budynków (%)", "Rakennusten LOD-kerroin (%)", "Byggnaders LOD-multiplikator (%)" } },
            { "Network LOD Distance", new[] { "네트워크 LOD 거리", "Distância de LOD das redes", "Netwerk-LOD-afstand", "Netværks-LOD-afstand", "LOD-avstand for nettverk", "Odległość LOD sieci", "Verkkojen LOD-etäisyys", "Nätverkens LOD-avstånd" } },
            { "Network LOD Multiplier (%)", new[] { "네트워크 LOD 배율 (%)", "Multiplicador de LOD das redes (%)", "Netwerk-LOD-factor (%)", "Netværks-LOD-multiplikator (%)", "LOD-multiplikator for nettverk (%)", "Mnożnik LOD sieci (%)", "Verkkojen LOD-kerroin (%)", "Nätverkens LOD-multiplikator (%)" } },
            { "Vehicle LOD Distance", new[] { "차량 LOD 거리", "Distância de LOD dos veículos", "Voertuig-LOD-afstand", "Køretøjers LOD-afstand", "LOD-avstand for kjøretøy", "Odległość LOD pojazdów", "Ajoneuvojen LOD-etäisyys", "Fordonens LOD-avstånd" } },
            { "Vehicle LOD Multiplier (%)", new[] { "차량 LOD 배율 (%)", "Multiplicador de LOD dos veículos (%)", "Voertuig-LOD-factor (%)", "Køretøjers LOD-multiplikator (%)", "LOD-multiplikator for kjøretøy (%)", "Mnożnik LOD pojazdów (%)", "Ajoneuvojen LOD-kerroin (%)", "Fordonens LOD-multiplikator (%)" } },
            { "Vehicle Render Distance", new[] { "차량 렌더링 거리", "Distância de renderização dos veículos", "Voertuig-renderafstand", "Køretøjers renderingsafstand", "Renderingsavstand for kjøretøy", "Odległość renderowania pojazdów", "Ajoneuvojen piirtoetäisyys", "Fordonens renderingsavstånd" } },
            { "Vehicle Render Multiplier (%)", new[] { "차량 렌더링 배율 (%)", "Multiplicador de renderização dos veículos (%)", "Voertuig-renderfactor (%)", "Køretøjers renderingsmultiplikator (%)", "Renderingsmultiplikator for kjøretøy (%)", "Mnożnik renderowania pojazdów (%)", "Ajoneuvojen piirtoetäisyyskerroin (%)", "Fordonens renderingsmultiplikator (%)" } },
            { "Shadow Distance", new[] { "그림자 거리", "Distância das sombras", "Schaduwafstand", "Skyggeafstand", "Skyggeavstand", "Odległość cieni", "Varjojen etäisyys", "Skuggavstånd" } },
            { "Shadow Distance Multiplier (%)", new[] { "그림자 거리 배율 (%)", "Multiplicador da distância das sombras (%)", "Schaduwafstandsfactor (%)", "Skyggeafstandsmultiplikator (%)", "Skyggeavstandsmultiplikator (%)", "Mnożnik odległości cieni (%)", "Varjoetäisyyden kerroin (%)", "Skuggavståndsmultiplikator (%)" } },
            { "Disable on startup", new[] { "시작 시 비활성화", "Desativar ao iniciar", "Uitschakelen bij opstarten", "Deaktiver ved opstart", "Deaktiver ved oppstart", "Wyłącz przy uruchomieniu", "Poista käytöstä käynnistettäessä", "Inaktivera vid start" } },
            { "Display current mode on Free Camera button", new[] { "자유 카메라 버튼에 현재 모드 표시", "Exibir o modo atual no botão de câmera livre", "Huidige modus weergeven op de Vrije-camera-knop", "Vis aktuel tilstand på knappen for frit kamera", "Vis gjeldende modus på fri-kamera-knappen", "Wyświetlaj bieżący tryb na przycisku wolnej kamery", "Näytä nykyinen tila vapaan kameran painikkeessa", "Visa aktuellt läge på fri kamera-knappen" } },
            { "Transparency LODs Fix", new[] { "투명 LOD 수정", "Correção de LODs transparentes", "Transparante LOD-correctie", "Rettelse af gennemsigtige LOD'er", "Fiks for gjennomsiktige LOD-er", "Poprawka przezroczystych LOD-ów", "Läpinäkyvien LODien korjaus", "Korrigering av transparenta LOD" } },
            { "Transparent assets stay in full detail up to the configured prop or building distance; this may affect performance.", new[] { "투명한 에셋은 설정한 소품 또는 건물 거리까지 최고 세부 묘사로 표시되며 성능에 영향을 줄 수 있습니다.", "Os objetos transparentes permanecem em detalhe máximo até a distância configurada para objetos ou edifícios; isso pode afetar o desempenho.", "Transparante objecten blijven volledig gedetailleerd tot de ingestelde afstand voor props of gebouwen; dit kan de prestaties beïnvloeden.", "Gennemsigtige objekter vises i fuld detalje op til den indstillede afstand for objekter eller bygninger; dette kan påvirke ydeevnen.", "Gjennomsiktige objekter vises med full detalj opp til den angitte avstanden for objekter eller bygninger; dette kan påvirke ytelsen.", "Przezroczyste obiekty zachowują pełne szczegóły do ustawionej odległości obiektów lub budynków; może to obniżyć wydajność.", "Läpinäkyvät kohteet näytetään täydellä tarkkuudella asetettuun esineiden tai rakennusten etäisyyteen asti, mikä voi heikentää suorituskykyä.", "Genomskinliga objekt visas med full detaljrikedom upp till det inställda avståndet för föremål eller byggnader, vilket kan påverka prestandan." } },
            { "Default maximum visibility distance", new[] { "기본 최대 표시 거리", "Distância máxima de visibilidade padrão", "Standaard maximale zichtafstand", "Standard maksimal synlighedsafstand", "Standard maksimal synlighetsavstand", "Domyślna maksymalna odległość widoczności", "Oletusarvoinen enimmäisnäkyvyys", "Standardavstånd för maximal synlighet" } },
            { "Minimum visibility distance", new[] { "최소 표시 거리", "Distância mínima de visibilidade", "Minimale zichtafstand", "Minimal synlighedsafstand", "Minimal synlighetsavstand", "Minimalna odległość widoczności", "Vähimmäisnäkyvyys", "Minsta synlighetsavstånd" } },
            { "LOD transition distance", new[] { "LOD 전환 거리", "Distância de transição de LOD", "LOD-overgangsafstand", "LOD-overgangsafstand", "LOD-overgangsavstand", "Odległość przejścia LOD", "LOD-siirtymäetäisyys", "LOD-övergångsavstånd" } },
            { "Distance multiplier", new[] { "거리 배율", "Multiplicador de distância", "Afstandsfactor", "Afstandsmultiplikator", "Avstandsmultiplikator", "Mnożnik odległości", "Etäisyyskerroin", "Avståndsmultiplikator" } },
            { "Restore transparency defaults", new[] { "투명도 기본값 복원", "Restaurar padrões de transparência", "Standaardwaarden voor transparantie herstellen", "Gendan standardindstillinger for gennemsigtighed", "Gjenopprett standardverdier for gjennomsiktighet", "Przywróć domyślne ustawienia przezroczystości", "Palauta läpinäkyvyyden oletusarvot", "Återställ standardvärden för transparens" } },
            { "Restore category defaults", new[] { "카테고리 기본값 복원", "Restaurar padrões da categoria", "Standaardwaarden van categorie herstellen", "Gendan kategoriens standardindstillinger", "Gjenopprett standardverdier for kategorien", "Przywróć domyślne ustawienia kategorii", "Palauta luokan oletusarvot", "Återställ kategorins standardvärden" } },
            { "Attention: Settings that are too high can reduce performance. Adjust them to suit your hardware.", new[] { "주의: 설정을 너무 높이면 성능이 저하될 수 있습니다.\n하드웨어 사양에 맞게 조정하세요.", "Atenção: configurações muito altas podem reduzir o desempenho.\nAjuste-as de acordo com o seu hardware.", "Let op: te hoge instellingen kunnen de prestaties verminderen.\nStem ze af op uw hardware.", "Bemærk: For høje indstillinger kan reducere ydeevnen.\nTilpas dem til din hardware.", "Merk: For høye innstillinger kan redusere ytelsen.\nTilpass dem til maskinvaren din.", "Uwaga: zbyt wysokie ustawienia mogą obniżyć wydajność.\nDostosuj je do swojego sprzętu.", "Huomio: liian korkeat asetukset voivat heikentää suorituskykyä.\nSäädä ne laitteistosi mukaan.", "Observera: för höga inställningar kan försämra prestandan.\nAnpassa dem efter din maskinvara." } },
            { "Settings backup", new[] { "설정 백업", "Backup das configurações", "Back-up van instellingen", "Sikkerhedskopi af indstillinger", "Sikkerhetskopi av innstillinger", "Kopia zapasowa ustawień", "Asetusten varmuuskopio", "Säkerhetskopia av inställningar" } },
            { "Save settings backup", new[] { "설정 백업 저장", "Salvar backup das configurações", "Back-up van instellingen opslaan", "Gem sikkerhedskopi af indstillinger", "Lagre sikkerhetskopi av innstillinger", "Zapisz kopię zapasową ustawień", "Tallenna asetusten varmuuskopio", "Spara säkerhetskopia av inställningar" } },
            { "Restore saved settings", new[] { "저장된 설정 복원", "Restaurar configurações salvas", "Opgeslagen instellingen herstellen", "Gendan gemte indstillinger", "Gjenopprett lagrede innstillinger", "Przywróć zapisane ustawienia", "Palauta tallennetut asetukset", "Återställ sparade inställningar" } },
            { "Settings backup saved successfully.", new[] { "설정 백업이 저장되었습니다.", "Backup das configurações salvo com sucesso.", "Back-up van instellingen is opgeslagen.", "Sikkerhedskopi af indstillinger gemt.", "Sikkerhetskopi av innstillinger lagret.", "Kopia zapasowa ustawień została zapisana.", "Asetusten varmuuskopio tallennettu.", "Säkerhetskopian av inställningarna har sparats." } },
            { "Could not save settings backup: ", new[] { "설정 백업을 저장할 수 없습니다: ", "Não foi possível salvar o backup das configurações: ", "Kan back-up van instellingen niet opslaan: ", "Kunne ikke gemme sikkerhedskopien af indstillingerne: ", "Kunne ikke lagre sikkerhetskopien av innstillingene: ", "Nie można zapisać kopii zapasowej ustawień: ", "Asetusten varmuuskopiota ei voitu tallentaa: ", "Det gick inte att spara säkerhetskopian av inställningarna: " } },
            { "Saved settings restored and applied.", new[] { "저장된 설정을 복원하고 적용했습니다.", "As configurações salvas foram restauradas e aplicadas.", "Opgeslagen instellingen zijn hersteld en toegepast.", "Gemte indstillinger er gendannet og anvendt.", "Lagrede innstillinger er gjenopprettet og tatt i bruk.", "Zapisane ustawienia zostały przywrócone i zastosowane.", "Tallennetut asetukset on palautettu ja otettu käyttöön.", "Sparade inställningar har återställts och tillämpats." } },
            { "Could not restore settings backup: ", new[] { "설정 백업을 복원할 수 없습니다: ", "Não foi possível restaurar o backup das configurações: ", "Kan back-up van instellingen niet herstellen: ", "Kunne ikke gendanne sikkerhedskopien af indstillingerne: ", "Kunne ikke gjenopprette sikkerhetskopien av innstillingene: ", "Nie można przywrócić kopii zapasowej ustawień: ", "Asetusten varmuuskopiota ei voitu palauttaa: ", "Det gick inte att återställa säkerhetskopian av inställningarna: " } },
            { "Reset all settings to defaults", new[] { "모든 설정을 기본값으로 초기화", "Redefinir todas as configurações", "Alle instellingen terugzetten naar standaardwaarden", "Nulstil alle indstillinger", "Tilbakestill alle innstillinger", "Przywróć wszystkie ustawienia domyślne", "Palauta kaikki asetukset oletusarvoihin", "Återställ alla inställningar till standardvärden" } },
            { "Reapply current settings", new[] { "현재 설정 다시 적용", "Reaplicar configurações atuais", "Huidige instellingen opnieuw toepassen", "Anvend aktuelle indstillinger igen", "Bruk gjeldende innstillinger på nytt", "Zastosuj ponownie bieżące ustawienia", "Ota nykyiset asetukset uudelleen käyttöön", "Tillämpa aktuella inställningar igen" } },
            { "Return to normal LOD mode", new[] { "일반 LOD 모드로 돌아가기", "Voltar ao modo LOD normal", "Terug naar normale LOD-modus", "Vend tilbage til normal LOD-tilstand", "Gå tilbake til normal LOD-modus", "Wróć do normalnego trybu LOD", "Palaa normaaliin LOD-tilaan", "Återgå till normalt LOD-läge" } },
            { "On", new[] { "켜짐", "Ligado", "Aan", "Til", "På", "Wł.", "Päällä", "På" } },
            { "Off", new[] { "꺼짐", "Desligado", "Uit", "Fra", "Av", "Wył.", "Pois", "Av" } }
        };

        private static readonly float[] TreeDistances = { 50f, 100f, 200f, 300f, 425f, 500f, 625f, 750f, 875f, 1000f, 1250f, 1500f, 2000f, 3000f, 4000f, 5000f, 10000f, 100000f };
        private static readonly float[] GeneralDistances = { 50f, 100f, 200f, 300f, 400f, 500f, 750f, 1000f, 1125f, 1250f, 1500f, 1750f, 2000f, 3000f, 4000f, 5000f, 10000f, 100000f };
        private static readonly float[] DecalDistances = { 50f, 100f, 200f, 300f, 400f, 500f, 750f, 1000f, 1250f, 1500f, 1750f, 2000f, 3000f, 4000f, 5000f, 10000f, 15000f, 20000f, 25000f, 100000f };
        private static readonly float[] VehicleRenderDistances = { 50f, 100f, 250f, 500f, 750f, 1000f, 1250f, 1500f, 2000f, 2500f, 3000f, 4000f, 5000f, 6000f, 10000f, 15000f, 20000f, 25000f, 100000f };
        private static readonly float[] ShadowDistances = { 50f, 100f, 250f, 500f, 750f, 1000f, 1250f, 1500f, 2000f, 2500f, 3000f, 4000f, 5000f, 6000f, 10000f, 15000f, 20000f, 25000f, 100000f };
        private static readonly string[] LanguageNames = { "English", "Français", "Español", "Deutsch", "Italiano", "简体中文", "Русский", "עברית", "日本語", "العربية", "한국어", "Português", "Nederlands", "Dansk", "Norsk", "Polski", "Suomi", "Svenska" };
        private const string SettingsBackupFileName = "ULOD_Updated_backup.xml";
        private static readonly List<OptionButton> OptionButtons = new List<OptionButton>();
        private static UIPanel _mainRoot;
        private static UIPanel _settingsPage;
        private static UIPanel _displayPage;
        private static UIButton _settingsTabButton;
        private static UIButton _displayTabButton;
        private static UIPanel _activeWindow;
        private static UILabel _activeWindowTitle;

        public static void OnSettingsUI(UIHelperBase helper)
        {
            var uiHelper = helper as UIHelper;
            var helperPanel = uiHelper != null ? uiHelper.self as UIScrollablePanel : null;
            var mainPanel = helperPanel != null ? helperPanel.parent as UIPanel : null;
            if (mainPanel == null)
            {
                AddOptionButton(helper, "Language", OpenLanguage);
                AddOptionButton(helper, "General", OpenGeneral);
                AddOptionButton(helper, "Maintenance", OpenMaintenance);
                AddOptionButton(helper, "Trees", OpenTrees);
                AddOptionButton(helper, "Props and decals", OpenProps);
                AddOptionButton(helper, "Buildings", OpenBuildings);
                AddOptionButton(helper, "Networks", OpenNetworks);
                AddOptionButton(helper, "Vehicles", OpenVehicles);
                AddOptionButton(helper, "Shadows", OpenShadows);
                AddOptionButton(helper, "Transparency", OpenTransparency);
                return;
            }

            if (_mainRoot != null && _mainRoot.parent == mainPanel)
            {
                return;
            }

            OptionButtons.Clear();
            foreach (UIComponent component in mainPanel.components)
            {
                component.isVisible = false;
            }

            mainPanel.autoLayout = true;
            mainPanel.autoLayoutDirection = LayoutDirection.Vertical;
            mainPanel.autoLayoutPadding = new RectOffset(0, 0, 0, 0);

            _mainRoot = mainPanel.AddUIComponent<UIPanel>();
            _mainRoot.name = "ULOD_SettingsRoot";
            _mainRoot.backgroundSprite = "MenuPanel2";
            _mainRoot.color = new Color32(28, 43, 58, 255);
            _mainRoot.width = mainPanel.width;
            _mainRoot.height = 620f;
            _mainRoot.clipChildren = true;

            var header = _mainRoot.AddUIComponent<UIPanel>();
            header.backgroundSprite = "GenericPanel";
            header.color = new Color32(13, 25, 36, 255);
            header.relativePosition = new Vector3(8f, 8f, 0f);
            header.width = _mainRoot.width - 16f;
            header.height = 112f;

            var title = header.AddUIComponent<UILabel>();
            title.autoSize = false;
            title.relativePosition = new Vector3(8f, 10f, 0f);
            title.width = header.width - 16f;
            title.height = 34f;
            title.text = "Ultimate Level Of Detail Updated";
            title.textScale = 1.25f;
            title.textAlignment = UIHorizontalAlignment.Center;
            title.pivot = UIPivotPoint.TopLeft;

            var credits = header.AddUIComponent<UILabel>();
            credits.text = "Original mod & concept by boformer\nUpdated & maintained by eX_409Phoenix.";
            credits.textScale = 0.85f;
            credits.textAlignment = UIHorizontalAlignment.Center;
            credits.verticalAlignment = UIVerticalAlignment.Middle;
            credits.relativePosition = new Vector3(8f, 48f, 0f);
            credits.autoSize = false;
            credits.width = header.width - 16f;
            credits.height = 54f;

            var tabsY = 132f;
            var tabSpacing = 8f;
            var tabWidth = (_mainRoot.width - 32f - tabSpacing) / 2f;
            _settingsTabButton = AddMainTabButton("Settings", new Vector3(8f, tabsY, 0f), tabWidth, true);
            _displayTabButton = AddMainTabButton("Display", new Vector3(8f + tabWidth + tabSpacing, tabsY, 0f), tabWidth, false);

            _settingsPage = _mainRoot.AddUIComponent<UIPanel>();
            _settingsPage.relativePosition = new Vector3(8f, tabsY + 52f, 0f);
            _settingsPage.width = _mainRoot.width - 16f;
            _settingsPage.height = _mainRoot.height - tabsY - 60f;
            _settingsPage.backgroundSprite = "GenericPanel";
            _settingsPage.color = new Color32(39, 57, 73, 220);

            _displayPage = _mainRoot.AddUIComponent<UIPanel>();
            _displayPage.relativePosition = _settingsPage.relativePosition;
            _displayPage.width = _settingsPage.width;
            _displayPage.height = _settingsPage.height;
            _displayPage.backgroundSprite = "GenericPanel";
            _displayPage.color = new Color32(39, 57, 73, 220);

            AddMainCategoryButton(_settingsPage, "Language", OpenLanguage, 0, 0, 1);
            AddMainCategoryButton(_settingsPage, "General", OpenGeneral, 0, 1, 1);
            AddMainCategoryButton(_settingsPage, "Maintenance", OpenMaintenance, 0, 2, 1);

            var tribute = _settingsPage.AddUIComponent<UILabel>();
            tribute.autoSize = false;
            tribute.relativePosition = new Vector3(24f, 190f, 0f);
            tribute.width = _settingsPage.width - 48f;
            tribute.height = 220f;
            tribute.text = WrapText(Text("A huge thank you to boformer for creating this essential mod that has enhanced our cities for years.\\n\\nTake full control of the beauty of your horizon and enjoy every detail of your creation!").Replace("\\n", "\n"), 48);
            tribute.textScale = 0.8f;
            tribute.textColor = new Color32(235, 240, 245, 255);
            tribute.textAlignment = UIHorizontalAlignment.Center;
            tribute.verticalAlignment = UIVerticalAlignment.Middle;

            AddMainCategoryButton(_displayPage, "Trees", OpenTrees, 0, 0, 2);
            AddMainCategoryButton(_displayPage, "Props and decals", OpenProps, 1, 0, 2);
            AddMainCategoryButton(_displayPage, "Buildings", OpenBuildings, 0, 1, 2);
            AddMainCategoryButton(_displayPage, "Networks", OpenNetworks, 1, 1, 2);
            AddMainCategoryButton(_displayPage, "Vehicles", OpenVehicles, 0, 2, 2);
            AddMainCategoryButton(_displayPage, "Shadows", OpenShadows, 1, 2, 2);
            AddMainCategoryButton(_displayPage, "Transparency", OpenTransparency, 0, 3, 2);

            var performanceWarning = _displayPage.AddUIComponent<UILabel>();
            performanceWarning.autoSize = false;
            performanceWarning.relativePosition = new Vector3(12f, 246f, 0f);
            performanceWarning.width = _displayPage.width - 24f;
            performanceWarning.height = 64f;
            performanceWarning.text = Text("Attention: Settings that are too high can reduce performance. Adjust them to suit your hardware.");
            performanceWarning.textScale = 0.8f;
            performanceWarning.textColor = new Color32(255, 205, 120, 255);
            performanceWarning.textAlignment = UIHorizontalAlignment.Center;
            performanceWarning.verticalAlignment = UIVerticalAlignment.Middle;

            SelectMainTab(true);
        }

        private static UIButton AddMainTabButton(string key, Vector3 position, float width, bool selected)
        {
            var button = CreateButton(_mainRoot, Text(key), position, width, 42f);
            button.textScale = 1f;
            button.normalBgSprite = selected ? "ButtonMenuHovered" : "ButtonMenu";
            button.eventClicked += (component, eventParam) => SelectMainTab(key == "Settings");
            return button;
        }

        private static void SelectMainTab(bool settingsSelected)
        {
            if (_settingsPage == null || _displayPage == null)
            {
                return;
            }

            _settingsPage.isVisible = settingsSelected;
            _displayPage.isVisible = !settingsSelected;
            _settingsTabButton.normalBgSprite = settingsSelected ? "ButtonMenuHovered" : "ButtonMenu";
            _displayTabButton.normalBgSprite = settingsSelected ? "ButtonMenu" : "ButtonMenuHovered";
        }

        private static void AddMainCategoryButton(UIComponent parent, string key, Action action, int column, int row, int columnCount)
        {
            var horizontalPadding = 12f;
            var spacing = 10f;
            var availableWidth = parent.width - horizontalPadding * 2f - spacing * (columnCount - 1);
            var buttonWidth = availableWidth / columnCount;
            var button = CreateButton(parent, Text(key), new Vector3(horizontalPadding + column * (buttonWidth + spacing), 14f + row * 58f, 0f), buttonWidth, 46f);
            button.textScale = 0.9f;
            button.eventClicked += (component, eventParam) => action();
            OptionButtons.Add(new OptionButton(key, button));
        }

        private static void AddOptionButton(UIHelperBase helper, string key, OnButtonClicked callback)
        {
            var button = helper.AddButton(Text(key), callback) as UIButton;
            if (button != null)
            {
                OptionButtons.Add(new OptionButton(key, button));
            }
        }

        private static void OpenWarnings()
        {
            OpenWindow("Warnings", builder =>
            {
                if (TrueLodTogglerMod.HasOtherLodTogglerLoaded())
                {
                    builder.AddStatus("Warning: another LOD Toggler mod is loaded; disable one to avoid competing LOD changes.");
                }

                if (TrueLodTogglerMod.IsAdaptivePropVisibilityDistanceLoaded())
                {
                    builder.AddStatus("Adaptive Prop Visibility Distance detected. Avoid duplicating prop-distance settings.");
                }

                if (RenderManager.LevelOfDetailFactor < 1.4f)
                {
                    builder.AddStatus("Set your 'Level Of Detail' graphics option to 'Very High' for good results.");
                }

                builder.AddStatus("Tree LOD distances above 2500m may cause rendering artifacts and heavy performance costs.");
            });
        }

        private static string WrapText(string text, int maxLineLength)
        {
            var wrappedText = new StringBuilder();
            var paragraphs = text.Split('\n');
            for (var i = 0; i < paragraphs.Length; i++)
            {
                if (i > 0)
                {
                    wrappedText.Append('\n');
                }

                var remaining = paragraphs[i].Trim();
                while (remaining.Length > maxLineLength)
                {
                    var breakAt = remaining.LastIndexOf(' ', Math.Min(maxLineLength, remaining.Length - 1));
                    if (breakAt <= 0)
                    {
                        breakAt = maxLineLength;
                    }

                    wrappedText.Append(remaining.Substring(0, breakAt).TrimEnd()).Append('\n');
                    remaining = remaining.Substring(breakAt).TrimStart();
                }

                wrappedText.Append(remaining);
            }

            return wrappedText.ToString();
        }

        private static string Text(string key)
        {
            var language = Configuration<TrueLodTogglerConfiguration>.Load().Language;
            var languageIndex = Array.IndexOf(LanguageNames, language);
            if (languageIndex < 0)
            {
                languageIndex = 0;
            }

            if (languageIndex >= 10)
            {
                string[] extendedTranslations;
                var extendedLanguageIndex = languageIndex - 10;
                if (ExtendedTranslations.TryGetValue(key, out extendedTranslations) && extendedLanguageIndex < extendedTranslations.Length)
                {
                    return extendedTranslations[extendedLanguageIndex];
                }
            }

            string[] translations;
            if (!Translations.TryGetValue(key, out translations))
            {
                return key;
            }

            if (languageIndex < translations.Length)
            {
                return translations[languageIndex];
            }

            string[] additionalTranslations;
            var additionalLanguageIndex = languageIndex - translations.Length;
            if (AdditionalTranslations.TryGetValue(key, out additionalTranslations) && additionalLanguageIndex < additionalTranslations.Length)
            {
                return additionalTranslations[additionalLanguageIndex];
            }

            return translations[0];
        }

        private static void OpenLanguage()
        {
            OpenWindow("Language", builder =>
            {
                var config = Configuration<TrueLodTogglerConfiguration>.Load();
                var languageStatus = builder.AddStatus(Text("Current language") + ": " + config.Language);
                var refreshStatus = builder.AddStatus(Text("Choose a language. Changes are saved immediately."));
                foreach (var language in LanguageNames)
                {
                    var selectedLanguage = language;
                    builder.AddButton(selectedLanguage, () => SelectLanguage(selectedLanguage, languageStatus, refreshStatus));
                }
            });
        }

        private static void SelectLanguage(string language, UILabel status, UILabel refreshStatus)
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            config.Language = language;
            Configuration<TrueLodTogglerConfiguration>.Save();
            TrueLodTogglerMod.Config = config;
            if (_activeWindowTitle != null)
            {
                _activeWindowTitle.text = Text("Language");
            }

            status.text = Text("Current language") + ": " + language;
            refreshStatus.text = Text("Language saved. New settings windows will use this language.");
            foreach (var optionButton in OptionButtons)
            {
                optionButton.Button.text = Text(optionButton.Key);
            }

            if (_settingsTabButton != null)
            {
                _settingsTabButton.text = Text("Settings");
            }

            if (_displayTabButton != null)
            {
                _displayTabButton.text = Text("Display");
            }
        }


        private static void OpenTrees()
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            OpenWindow("Trees", builder =>
            {
                builder.AddDistance("Tree LOD Distance", TreeDistances, config.TreeLodDistance, value =>
                {
                    config.TreeLodDistance = value;
                    SaveAndQueue(LodRefreshFlags.Trees);
                }, "Tree LOD Multiplier (%)", config.TreeLodMultiplier, value =>
                {
                    config.TreeLodMultiplier = value;
                    SaveAndQueue(LodRefreshFlags.Trees);
                });
                builder.AddButton("Restore category defaults", () => RestoreCategoryDefaults(config, () =>
                {
                    config.TreeLodDistance = 750f;
                    config.TreeLodMultiplier = 100f;
                }, LodRefreshFlags.Trees, OpenTrees));
            });
        }

        private static void OpenProps()
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            OpenWindow("Props and decals", builder =>
            {
                builder.AddDistance("Prop LOD Distance", GeneralDistances, config.PropLodDistance, value =>
                {
                    config.PropLodDistance = value;
                    SaveAndQueue(LodRefreshFlags.Props);
                }, "Prop LOD Multiplier (%)", config.PropLodMultiplier, value =>
                {
                    config.PropLodMultiplier = value;
                    SaveAndQueue(LodRefreshFlags.Props);
                });
                builder.AddDistance("Decal Prop Fade Distance", DecalDistances, config.DecalPropFadeDistance, value =>
                {
                    config.DecalPropFadeDistance = value;
                    SaveAndQueue(LodRefreshFlags.Props);
                }, "Decal Fade Multiplier (%)", config.DecalPropFadeMultiplier, value =>
                {
                    config.DecalPropFadeMultiplier = value;
                    SaveAndQueue(LodRefreshFlags.Props);
                });
                builder.AddButton("Restore category defaults", () => RestoreCategoryDefaults(config, () =>
                {
                    config.PropLodDistance = 1000f;
                    config.PropLodMultiplier = 100f;
                    config.DecalPropFadeDistance = 1000f;
                    config.DecalPropFadeMultiplier = 100f;
                }, LodRefreshFlags.Props, OpenProps));
            });
        }

        private static void OpenBuildings()
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            OpenWindow("Buildings", builder =>
            {
                builder.AddDistance("Building LOD Distance", GeneralDistances, config.BuildingLodDistance, value =>
                {
                    config.BuildingLodDistance = value;
                    SaveAndQueue(LodRefreshFlags.Buildings);
                }, "Building LOD Multiplier (%)", config.BuildingLodMultiplier, value =>
                {
                    config.BuildingLodMultiplier = value;
                    SaveAndQueue(LodRefreshFlags.Buildings);
                });
                builder.AddButton("Restore category defaults", () => RestoreCategoryDefaults(config, () =>
                {
                    config.BuildingLodDistance = 1000f;
                    config.BuildingLodMultiplier = 100f;
                }, LodRefreshFlags.Buildings, OpenBuildings));
            });
        }

        private static void OpenNetworks()
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            OpenWindow("Networks", builder =>
            {
                builder.AddDistance("Network LOD Distance", GeneralDistances, config.NetworkLodDistance, value =>
                {
                    config.NetworkLodDistance = value;
                    SaveAndQueue(LodRefreshFlags.Networks);
                }, "Network LOD Multiplier (%)", config.NetworkLodMultiplier, value =>
                {
                    config.NetworkLodMultiplier = value;
                    SaveAndQueue(LodRefreshFlags.Networks);
                });
                builder.AddButton("Restore category defaults", () => RestoreCategoryDefaults(config, () =>
                {
                    config.NetworkLodDistance = 1000f;
                    config.NetworkLodMultiplier = 100f;
                }, LodRefreshFlags.Networks, OpenNetworks));
            });
        }

        private static void OpenVehicles()
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            OpenWindow("Vehicles", builder =>
            {
                builder.AddDistance("Vehicle LOD Distance", GeneralDistances, config.VehicleLodDistance, value =>
                {
                    config.VehicleLodDistance = value;
                    SaveAndQueue(LodRefreshFlags.Vehicles);
                }, "Vehicle LOD Multiplier (%)", config.VehicleLodMultiplier, value =>
                {
                    config.VehicleLodMultiplier = value;
                    SaveAndQueue(LodRefreshFlags.Vehicles);
                });
                builder.AddDistance("Vehicle Render Distance", VehicleRenderDistances, config.VehicleRenderDistance, value =>
                {
                    config.VehicleRenderDistance = value;
                    SaveAndQueue(LodRefreshFlags.Vehicles);
                }, "Vehicle Render Multiplier (%)", config.VehicleRenderMultiplier, value =>
                {
                    config.VehicleRenderMultiplier = value;
                    SaveAndQueue(LodRefreshFlags.Vehicles);
                });
                builder.AddButton("Restore category defaults", () => RestoreCategoryDefaults(config, () =>
                {
                    config.VehicleLodDistance = 400f;
                    config.VehicleLodMultiplier = 100f;
                    config.VehicleRenderDistance = 2000f;
                    config.VehicleRenderMultiplier = 100f;
                }, LodRefreshFlags.Vehicles, OpenVehicles));
            });
        }

        private static void OpenShadows()
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            OpenWindow("Shadows", builder =>
            {
                builder.AddDistance("Shadow Distance", ShadowDistances, config.ShadowDistance, value =>
                {
                    config.ShadowDistance = value;
                    SaveAndQueue(LodRefreshFlags.Shadows);
                }, "Shadow Distance Multiplier (%)", config.ShadowMultiplier, value =>
                {
                    config.ShadowMultiplier = value;
                    SaveAndQueue(LodRefreshFlags.Shadows);
                });
                builder.AddButton("Restore category defaults", () => RestoreCategoryDefaults(config, () =>
                {
                    config.ShadowDistance = 10000f;
                    config.ShadowMultiplier = 100f;
                }, LodRefreshFlags.Shadows, OpenShadows));
            });
        }

        private static void OpenGeneral()
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            OpenWindow("General", builder =>
            {
                builder.AddToggle("Disable on startup", config.VanillaModeOnStartup, value =>
                {
                    config.VanillaModeOnStartup = value;
                    Configuration<TrueLodTogglerConfiguration>.Save();
                });
                builder.AddToggle("Display current mode on Free Camera button", config.FreeCameraButtonDisplay, value =>
                {
                    config.FreeCameraButtonDisplay = value;
                    Configuration<TrueLodTogglerConfiguration>.Save();
                    TrueLodTogglerMod.UpdateFreeCameraButton();
                });
                builder.AddButton("Warnings", OpenWarnings);
            });
        }

        private static void OpenTransparency()
        {
            var config = Configuration<TrueLodTogglerConfiguration>.Load();
            OpenWindow("Transparency", builder =>
            {
                builder.AddToggle("Transparency LODs Fix", config.TransparencyLodsFix, value =>
                {
                    config.TransparencyLodsFix = value;
                    Configuration<TrueLodTogglerConfiguration>.Save();
                    TrueLodTogglerMod.Config = config;
                    LodUpdater.UpdateAll();
                });
                builder.AddStatus("Transparent assets stay in full detail up to the configured prop or building distance; this may affect performance.");

                builder.AddSectionHeader("Buildings");
                builder.AddValueSlider("Default maximum visibility distance", 500f, 100000f, 500f, config.BuildingTransparencyFallbackDistance, "m", value =>
                {
                    config.BuildingTransparencyFallbackDistance = value;
                    QueueTransparencyRefresh(config);
                });
                builder.AddValueSlider("Minimum visibility distance", 1f, 1000f, 1f, config.BuildingTransparencyMinimumDistance, "m", value =>
                {
                    config.BuildingTransparencyMinimumDistance = value;
                    QueueTransparencyRefresh(config);
                });
                builder.AddValueSlider("LOD transition distance", 5f, 100f, 1f, config.BuildingTransparencyLodTransitionMultiplier, "%", value =>
                {
                    config.BuildingTransparencyLodTransitionMultiplier = value;
                    QueueTransparencyRefresh(config);
                });

                builder.AddSectionHeader("Props and decals");
                builder.AddValueSlider("Default maximum visibility distance", 500f, 100000f, 500f, config.PropTransparencyFallbackDistance, "m", value =>
                {
                    config.PropTransparencyFallbackDistance = value;
                    QueueTransparencyRefresh(config);
                });
                builder.AddValueSlider("Minimum visibility distance", 1f, 1000f, 1f, config.PropTransparencyMinimumDistance, "m", value =>
                {
                    config.PropTransparencyMinimumDistance = value;
                    QueueTransparencyRefresh(config);
                });
                builder.AddValueSlider("Distance multiplier", 1f, 1000f, 1f, config.PropTransparencyDistanceMultiplier, "%", value =>
                {
                    config.PropTransparencyDistanceMultiplier = value;
                    QueueTransparencyRefresh(config);
                });
                builder.AddValueSlider("LOD transition distance", 5f, 100f, 1f, config.PropTransparencyLodTransitionMultiplier, "%", value =>
                {
                    config.PropTransparencyLodTransitionMultiplier = value;
                    QueueTransparencyRefresh(config);
                });

                builder.AddButton("Restore transparency defaults", () =>
                {
                    config.BuildingTransparencyFallbackDistance = 1000f;
                    config.BuildingTransparencyMinimumDistance = 100f;
                    config.BuildingTransparencyLodTransitionMultiplier = 25f;
                    config.PropTransparencyFallbackDistance = 1000f;
                    config.PropTransparencyMinimumDistance = 100f;
                    config.PropTransparencyDistanceMultiplier = 100f;
                    config.PropTransparencyLodTransitionMultiplier = 25f;
                    TrueLodTogglerMod.Config = config;
                    Configuration<TrueLodTogglerConfiguration>.Save();
                    LodUpdater.UpdateAll();
                    CloseWindow();
                    OpenTransparency();
                });
            });
        }

        private static void QueueTransparencyRefresh(TrueLodTogglerConfiguration config)
        {
            TrueLodTogglerMod.Config = config;
            SaveAndQueue(LodRefreshFlags.Props | LodRefreshFlags.Buildings);
        }

        private static void RestoreCategoryDefaults(TrueLodTogglerConfiguration config, Action restoreValues, LodRefreshFlags refreshFlags, Action reopenCategory)
        {
            restoreValues();
            TrueLodTogglerMod.Config = config;
            Configuration<TrueLodTogglerConfiguration>.Save();
            LodUpdater.QueueRefresh(refreshFlags);
            CloseWindow();
            reopenCategory();
        }

        private static void OpenMaintenance()
        {
            OpenWindow("Maintenance", builder =>
            {
                var backupStatus = builder.AddStatus(Text("Settings backup") + ": " + SettingsBackupFileName);
                builder.AddButton("Save settings backup", () =>
                {
                    try
                    {
                        Configuration<TrueLodTogglerConfiguration>.SaveBackup(SettingsBackupFileName);
                        backupStatus.text = Text("Settings backup saved successfully.");
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                        backupStatus.text = Text("Could not save settings backup: ") + e.Message;
                    }
                });
                builder.AddButton("Restore saved settings", () =>
                {
                    try
                    {
                        TrueLodTogglerMod.Config = Configuration<TrueLodTogglerConfiguration>.RestoreBackup(SettingsBackupFileName);
                        TrueLodTogglerMod.Mode = LodTogglerMode.Normal;
                        LodUpdater.UpdateAll();
                        TrueLodTogglerMod.UpdateFreeCameraButton();
                        backupStatus.text = Text("Saved settings restored and applied.");
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                        backupStatus.text = Text("Could not restore settings backup: ") + e.Message;
                    }
                });
                builder.AddButton("Reset all settings to defaults", () =>
                {
                    TrueLodTogglerMod.Config = Configuration<TrueLodTogglerConfiguration>.Reset();
                    TrueLodTogglerMod.Mode = LodTogglerMode.Normal;
                    LodUpdater.UpdateAll();
                    TrueLodTogglerMod.UpdateFreeCameraButton();
                    CloseWindow();
                });
                builder.AddButton("Reapply current settings", () => LodUpdater.UpdateAll());
                builder.AddButton("Return to normal LOD mode", () =>
                {
                    TrueLodTogglerMod.Mode = LodTogglerMode.Normal;
                    LodUpdater.UpdateAll();
                    TrueLodTogglerMod.UpdateFreeCameraButton();
                });
            });
        }

        private static void SaveAndQueue(LodRefreshFlags flags)
        {
            LodUpdater.QueueRefresh(flags);
        }

        private static void OpenWindow(string title, Action<SettingsPanelBuilder> populate)
        {
            CloseWindow();
            var view = UIView.GetAView();
            if (view == null)
            {
                return;
            }

            _activeWindow = view.AddUIComponent(typeof(UIPanel)) as UIPanel;
            if (_activeWindow == null)
            {
                return;
            }

            title = Text(title);
            _activeWindow.name = "ULOD_" + title.Replace(' ', '_');
            _activeWindow.backgroundSprite = "MenuPanel2";
            _activeWindow.color = new Color32(45, 45, 45, 245);
            _activeWindow.width = 620f;
            _activeWindow.height = 520f;

            var header = _activeWindow.AddUIComponent<UIDragHandle>();
            header.name = "ULOD_WindowDragHandle";
            header.target = _activeWindow;
            header.relativePosition = new Vector3(0f, 0f, 0f);
            header.width = _activeWindow.width;
            header.height = 48f;

            _activeWindowTitle = _activeWindow.AddUIComponent<UILabel>();
            _activeWindowTitle.text = title;
            _activeWindowTitle.textScale = 1.1f;
            _activeWindowTitle.relativePosition = new Vector3(18f, 12f, 0f);
            _activeWindowTitle.width = 500f;
            _activeWindowTitle.height = 28f;

            var closeButton = CreateButton(_activeWindow, "X", new Vector3(570f, 8f, 0f), 34f, 30f);
            closeButton.eventClicked += (component, eventParam) => CloseWindow();

            var builder = new SettingsPanelBuilder(_activeWindow);
            populate(builder);
            _activeWindow.height = Mathf.Max(170f, builder.NextY + 20f);
            _activeWindow.relativePosition = new Vector3((view.fixedWidth - _activeWindow.width) / 2f, (view.fixedHeight - _activeWindow.height) / 2f, 0f);
            UIView.PushModal(_activeWindow);
            view.BringToFront(_activeWindow);
        }

        private static void CloseWindow()
        {
            if (_activeWindow != null)
            {
                if (UIView.GetModalComponent() == _activeWindow)
                {
                    UIView.PopModal();
                }

                var view = UIView.GetAView();
                if (view != null && view.panelsLibraryModalEffect is UIComponent modalEffect)
                {
                    if (!UIView.HasModalInput())
                    {
                        modalEffect.opacity = 0f;
                        modalEffect.Hide();
                    }
                    else
                    {
                        modalEffect.zOrder = UIView.GetModalComponent().zOrder - 1;
                    }
                }

                UnityEngine.Object.Destroy(_activeWindow.gameObject);
                _activeWindow = null;
                _activeWindowTitle = null;
            }
        }

        private static UIButton CreateButton(UIComponent parent, string text, Vector3 position, float width, float height)
        {
            var button = parent.AddUIComponent<UIButton>();
            button.text = Text(text);
            button.textScale = 0.8f;
            button.normalBgSprite = "ButtonMenu";
            button.hoveredBgSprite = "ButtonMenuHovered";
            button.pressedBgSprite = "ButtonMenuPressed";
            button.disabledBgSprite = "ButtonMenuDisabled";
            button.relativePosition = position;
            button.width = width;
            button.height = height;
            return button;
        }

        private static int FindIndex(float[] values, float value)
        {
            var closestIndex = 0;
            var closestDifference = Mathf.Abs(values[0] - value);
            for (var index = 1; index < values.Length; index++)
            {
                var difference = Mathf.Abs(values[index] - value);
                if (difference < closestDifference)
                {
                    closestIndex = index;
                    closestDifference = difference;
                }
            }

            return closestIndex;
        }

        private sealed class OptionButton
        {
            public readonly string Key;
            public readonly UIButton Button;

            public OptionButton(string key, UIButton button)
            {
                Key = key;
                Button = button;
            }
        }

        private sealed class SettingsPanelBuilder
        {
            private readonly UIPanel _panel;
            public float NextY { get; private set; }

            public SettingsPanelBuilder(UIPanel panel)
            {
                _panel = panel;
                NextY = 62f;
            }

            public void AddDistance(string label, float[] values, float selectedValue, Action<float> onDistanceChanged, string multiplierLabel, float multiplier, Action<float> onMultiplierChanged)
            {
                var selectedIndex = FindIndex(values, selectedValue);
                var selectedDistance = values[selectedIndex];
                AddSlider(label, 0f, values.Length - 1f, 1f, selectedIndex,
                    index => Mathf.RoundToInt(values[(int)index]) + "m",
                    index => onDistanceChanged(values[(int)index]));
                if (!Mathf.Approximately(selectedValue, selectedDistance))
                {
                    onDistanceChanged(selectedDistance);
                }

                NextY += 10f;
                AddMultiplier(multiplierLabel, multiplier, onMultiplierChanged);
            }

            public void AddToggle(string label, bool value, Action<bool> onChanged)
            {
                var button = CreateButton(_panel, GetToggleText(label, value), new Vector3(20f, NextY, 0f), 540f, 36f);
                button.eventClicked += (component, eventParam) =>
                {
                    value = !value;
                    button.text = GetToggleText(label, value);
                    onChanged(value);
                };
                NextY += 48f;
            }

            public void AddButton(string label, Action action)
            {
                var button = CreateButton(_panel, label, new Vector3(20f, NextY, 0f), 540f, 36f);
                button.eventClicked += (component, eventParam) => action();
                NextY += 48f;
            }

            public UILabel AddStatus(string text)
            {
                var status = _panel.AddUIComponent<UILabel>();
                status.text = Text(text);
                status.textScale = 0.75f;
                status.relativePosition = new Vector3(20f, NextY, 0f);
                status.width = 560f;
                status.height = 36f;
                NextY += 42f;
                return status;
            }

            public void AddSectionHeader(string label)
            {
                var header = _panel.AddUIComponent<UILabel>();
                header.text = Text(label);
                header.textScale = 0.9f;
                header.textColor = new Color32(220, 230, 240, 255);
                header.relativePosition = new Vector3(20f, NextY, 0f);
                header.width = 540f;
                header.height = 24f;
                NextY += 30f;
            }

            public void AddValueSlider(string label, float minValue, float maxValue, float stepSize, float value, string unit, Action<float> onChanged)
            {
                AddSlider(label, minValue, maxValue, stepSize, value,
                    selectedValue => Mathf.RoundToInt(selectedValue) + unit,
                    onChanged);
            }

            private void AddMultiplier(string label, float value, Action<float> onChanged)
            {
                AddSlider(label, 0f, 1000f, 1f, value,
                    selectedValue => Mathf.RoundToInt(selectedValue) + "%",
                    onChanged);
            }

            private void AddSlider(string label, float minValue, float maxValue, float stepSize, float value, Func<float, string> formatValue, Action<float> onChanged)
            {
                var valueLabel = _panel.AddUIComponent<UILabel>();
                label = Text(label);
                valueLabel.text = label + ": " + formatValue(value);
                valueLabel.textScale = 0.75f;
                valueLabel.relativePosition = new Vector3(20f, NextY, 0f);
                valueLabel.width = 540f;
                valueLabel.height = 20f;

                var slider = _panel.AddUIComponent<UISlider>();
                slider.atlas = UIView.GetAView().defaultAtlas;
                slider.backgroundSprite = "ButtonMenu";
                slider.color = new Color32(70, 70, 70, 255);
                slider.enableMouseWheel = false;
                slider.minValue = minValue;
                slider.maxValue = maxValue;
                slider.stepSize = stepSize;
                slider.orientation = UIOrientation.Horizontal;
                slider.relativePosition = new Vector3(20f, NextY + 22f, 0f);
                slider.width = 540f;
                slider.height = 18f;

                var thumb = slider.AddUIComponent<UISprite>();
                thumb.atlas = slider.atlas;
                thumb.spriteName = "ButtonMenu";
                thumb.color = new Color32(210, 210, 210, 255);
                thumb.width = 18f;
                thumb.height = 18f;
                slider.thumbObject = thumb;
                slider.value = Mathf.Clamp(value, minValue, maxValue);

                slider.eventValueChanged += (component, selectedValue) =>
                {
                    var roundedValue = Mathf.Clamp(Mathf.Round(selectedValue / stepSize) * stepSize, minValue, maxValue);
                    valueLabel.text = label + ": " + formatValue(roundedValue);
                    onChanged(roundedValue);
                };
                NextY += 48f;
            }

            private static string GetToggleText(string label, bool value)
            {
                return Text(label) + ": " + Text(value ? "On" : "Off");
            }
        }

    }
}
