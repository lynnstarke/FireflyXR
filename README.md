# FireflyXR  - README

## 1.1 Allgemeine Projektinformationen

**Projektname:** FireflyXR

**Kurze Beschreibung:**  
Diese Mixed Reality Anwendung für Meta Quest bietet drei Hauptfunktionen zur Erweiterung der räumlichen Wahrnehmung und Navigation im Einsatzkontext der Feuerwehr:
1. Hinderniserkennung mit visueller Rauchüberlagerung
2. Personenerkennung und -kennzeichnung mittels Gaze-Interaktion  
3. Pfadverfolgung mit visueller Darstellung und Statistiken

**Gruppenmitglieder:**
- Laura Preißer
- Suhal Enayat
- Lynn Starke

---

## 1.2 Konzeptbeschreibung

### Nutzungskontext
Die Anwendung wurde für den Einsatz in Innenräumen entwickelt, in denen Nutzer Unterstützung bei der räumlichen Orientierung, Hinderniserkennung und Kameradenidentifikation benötigen. Mögliche Einsatzszenarien umfassen:
- * **Kameraden- & Vitalerkennung:** Truppführer erkennt im Innenangriff, welcher Kamerad sich in welchem Raum befindet, wie hoch Belastung und Sauerstoffverbrauch sind und kann bei kritischen Werten sofort eingreifen oder Rückzug anordnen.
* **Virtueller Schlauch (Wegmarkierung):** Beim Vordringen in verwinkelte Gebäude ohne Sicht bleibt der genaue Laufweg sichtbar, sodass Einsatzkräfte auch unter Stress oder bei Orientierungslosigkeit gezielt zum Eingang zurückfinden.
* **Hinderniserkennung im Rauch:** In verrauchten Fluren und Räumen werden Trümmer, Wände oder blockierte Durchgänge frühzeitig markiert, um Zusammenstöße, Stürze oder gefährliche Fehlbewegungen zu vermeiden.


### Tech Set-Up

**MR-Device:**  
Meta Quest 3(S) - Bietet hochauflösendes Passthrough für präzise Umgebungsdarstellung und ermöglicht nahtlose Überlagerung von virtuellen Elementen mit der realen Welt.

**Tracking:**  
- **Inside-Out Tracking (Quest):** Für präzise Kopf- und Handverfolgung ohne externe Sensoren
- **Meta Reality Utility Kit (MRUK):** Für Raumverständnis und Hinderniserkennung durch Scene Model API
- **Spatial Anchors:** Zur persistenten Platzierung von Markierungen im physischen Raum

**Interaction:**
- **Gaze-based Interaction:** Intuitive Personenauswahl durch Blickrichtung
- **Input System:** Toggle-Mechanismen zum Aktivieren/Deaktivieren einzelner Features

**Begründung:**  
Die Kombination aus Passthrough, MRUK und Gaze Tracking ermöglicht eine nahtlose Integration virtueller Informationen in die reale Umgebung. Das Passthrough-Display ist essentiell, um gleichzeitig die reale Umgebung wahrzunehmen und augmentierte Informationen zu erhalten. MRUK liefert semantisches Raumverständnis (Wände, Möbel, Hindernisse), das für kontextbewusste Features notwendig ist.

### Hauptfunktionen

1. **Smoke Obstacle Detection:** Visuelle Hervorhebung von Hindernissen mit zusätzlichem Rauch-Overlay-Effekt
2. **Gaze Person Tracking:** Personenerkennung und -kennzeichnung mittels Blicksteuerung
3. **Path Tracking System:** Aufzeichnung und Visualisierung zurückgelegter Wege mit Statistiken

---

## 1.3 Feature Scope (Kernfeatures)

### Feature 1: Smoke Obstacle Detection & Highlighting

**Beschreibung:**  
Dieses Feature nutzt MRUK (Meta Reality Utility Kit), um Hindernisse im Raum (Wände, Möbel) zu identifizieren und visuell hervorzuheben. Es wird zusätzlich ein Rauch-Overlay über das Passthrough-Bild gelegt, um eine schlechte Sicht zu simulieren.

**XR-Mehrwert:**
- **Räumliches Verständnis:** Nutzt Scene API für semantische Raumerfassung
- **Passthrough-Integration:** Overlay-Effekte direkt im Passthrough-Sichtfeld
- **Objekterkennung:** Durch Effect-Mesh, Skript und Shader

**Relevanz:**  
Erhöht die Sicherheit in unbekannten Umgebungen und kann als Assistenzsystem bei eingeschränkter Sicht dienen. Der XR-Mehrwert liegt in der direkten Augmentation der realen Umgebung mit Warnhinweisen.

**Implementierte Komponenten:**
- `SmokeObstacleFeature.cs` - Hauptsteuerung
- `SmokeOverlayController.cs` - Visueller Raucheffekt
- `ObstacleDetector.cs` - Distanzbasierte Detektion
- `Eigens erstellter Shader im Materials Ordner` - Simuliert durch Effekte unmittelbare Gefahr

---

### Feature 2: Gaze Person Selection & Labeling

**Beschreibung:**  
Nutzer können durch Blickkontakt Personen im Raum auswählen und persistent mit deren Vitalparametern oder spezifischen, im Einsatzkontext benötigten Daten beschriften. Das System nutzt Gaze-Tracking, um eine natürliche, berührungsfreie Interaktion zu ermöglichen. Beschriftungen bleiben am Kopf der Person verankert.

**XR-Mehrwert:**
- **Gaze Interaction:** Natürliche Auswahl ohne Handcontroller
- **Passthrough Context:** Labels erscheinen direkt neben realen Personen
- **Hands-free Operation:** Ideal für Situationen, in denen Hände nicht frei sind

**Relevanz:**  
Die Vitalerkennung erhöht die Sicherheit im Einsatz, indem sie den körperlichen Zustand der Einsatzkräfte jederzeit sichtbar macht. Kritische Veränderungen wie Erschöpfung oder Sauerstoffmangel können früh erkannt werden, bevor sie zu gefährlichen Situationen führen. So unterstützt sie schnelle Entscheidungen, schützt Kameraden und kann im Ernstfall Leben retten.

**Implementierte Komponente:**
- `GazeActivatedLabel.cs` - Gaze Tracking Manager, überprüft ob Person im Sichtfeld ist

---

### Feature 3: Path Tracking & Visualization

**Beschreibung:**  
Das System zeichnet den zurückgelegten Weg des Nutzers auf und visualisiert ihn als 3D-Linie im Raum. Ein HUD zeigt Statistiken wie zurückgelegte Distanz und verstrichene Zeit an. Pfadsegmente werden als Spatial Anchors gespeichert.

**XR-Mehrwert:**
- **3D Path Visualization:** Darstellung des Weges im echten 3D-Raum
- **Spatial Persistence:** Pfad bleibt räumlich verankert, auch bei Kopfbewegung
- **World-locked UI:** HUD folgt dem Nutzer, Pfad bleibt in der Welt
- **Real-scale Measurement:** Präzise Distanzmessung im physischen Raum

**Relevanz:**  
Nützlich für Navigationstraining, Raumanalyse oder Dokumentation von Bewegungsmustern. Die räumliche Visualisierung eines Pfades ist ein klassischer XR-Use-Case, der in 2D nicht möglich ist.

**Implementierte Komponenten:**
- `PathTrackingFeature.cs` - Feature-Manager
- `PathSystemController.cs` - Hauptsteuerung
- `PathTracker.cs` - Positionstracking
- `PathVisualizer.cs` - 3D-Linien-Rendering
- `PathAnchorManager.cs` - Spatial Anchor-Verwaltung
- `PathHUD.cs` - UI für Statistiken

---

## 1.4 Prototyp

### Ausgewählter Teil und Begründung
Wir haben uns entschieden, alle drei Kernfeatures prototypisch umzusetzen, um die Vielfalt möglicher XR-Interaktionen zu demonstrieren. Der Fokus lag dabei auf der technischen Machbarkeit der MRUK-Integration und Spatial Anchors, da diese das größte Risiko darstellten.

### Interaktionstechniken

**Gewählte Techniken:**
1. **Gaze-based Selection** - Natürliche, berührungsfreie Auswahl durch Blickrichtung
2. **Button/Toggle Input** - Aktivierung/Deaktivierung von Features via Input System
3. **Spatial Anchors** - Persistente Platzierung von Objekten im Raum

**Begründung:**  
Gaze-Interaction ist intuitiv und hands-free, ideal für MR-Szenarien. Spatial Anchors sind essentiell für räumlich verankerte Informationen. Das Input System bietet Flexibilität für Controller- und Hand-Tracking-Input.

### Feature-Übersicht

**Geplante Kernfeatures:**
1. Smoke Obstacle Detection & Highlighting
2. Gaze Person Selection & Labeling  
3. Path Tracking & Visualization

**Tatsächlich implementierte Features:**
1. **Smoke Obstacle Feature** - Vollständig implementiert mit MRUK-Integration
   - Hindernishervorhebung
   - Rauch-Overlay-Effekt
   - Toggle-Funktion
   
2. **Gaze Person Feature** - Vollständig implementiert
   - Gaze-Raycasting
   - Spatial Labels
   - Automatische Platzierung (an 3D Modell einer Person)
   
3. **Path Tracking Feature** - Vollständig implementiert
   - Echtzeit-Pfadaufzeichnung
   - 3D-Visualisierung
   - Statistik-HUD

---

## 1.5 Externe Ressourcen

### Unity Packages
- **Meta XR SDK All** (v83.0.1) - Meta Quest Integration
- **Unity Input System** (v1.14.2) - Moderne Input-Verwaltung
- **XR Interaction Toolkit** (v3.2.2) - XR-Interaktionssysteme
- **Universal Render Pipeline** (v17.2.0) - Rendering Pipeline
- **TextMeshPro** - UI-Text-Rendering

### 3D-Modelle & Assets
- **Meta MR Template Assets** - Basisobjekte und Controller-Modelle (unverändert verwendet)
- **XR Hands Sample Assets** (v1.7.1) - Hand-Visualisierung (unverändert)
- **male_003.fbx.fbx** - Low Poly 3D Modell einer Person

### Scripts & Bibliotheken
- **Meta.XR.MRUtilityKit** - MRUK-Integration für Scene Understanding
- **Newtonsoft.Json** (v3.2.1) - JSON-Serialisierung

**Änderungen:**  
Keine externen Assets wurden modifiziert. Alle Features wurden mit eigenen Scripts entwickelt, die auf den SDK-Funktionen aufbauen.

---

## 1.6 Technische Details und Installation

### Unity-Version
**Unity 6000.0.2f1 (Unity 6)**

### Dateistruktur

```
Assets/
├── Scenes/
│   ├── MainScene.unity
│   ├── FeatureSuhal.unity
│   ├── FeatureLaura.unity
│   └── PathTracking.unity
│
├── Scripts/
│   └── Features/
│       ├── FeatureSuhal/
│       ├── FeatureLaura/
│       └── PathTracking/
│
├── Prefabs/
├── Materials/
└── MRTemplateAssets/
```

### Installationsanleitung

1. **Projekt in Unity öffnen** (Unity 6000.0.2 erforderlich)
2. **Build Settings:**
   - Platform: Android
   - Target Device: Meta Quest 3
3. **Szene starten:** `MainScene.unity` (empfohlen)
4. **Für Quest Build:**
   - File → Build Settings → Android
   - Build and Run auf verbundenem Quest-Gerät

### Demo-Anleitung

**Start-Szene:** `MainScene.unity`

**Reihenfolge für Demo:**

1. **App starten** - MainScene lädt automatisch
2. **Raum scannen** (falls nicht bereits geschehen) - Quest Room Setup
3. **Feature 1 testen - Smoke Obstacle:**
   - Auf Hindernisse zugehen
   - Beobachten, was alles als Hindernis markiert worden ist
   - Toggle mit [A-Button] um Smoke-Overlay zu aktivieren
   
4. **Feature 2 testen - Gaze Person:**
   - Person-Placeholder anschauen
   - Label erscheint automatisch
   - Label bleibt räumlich verankert
   
5. **Feature 3 testen - Path Tracking:**
   - Im Raum bewegen
   - Pfad-Linie wird sichtbar
   - HUD zeigt Distanz und Zeit

**Alternative:** Einzelne Features können in ihren dedizierten Szenen getestet werden:
- `Feature Suhal.unity` - Nur Smoke Obstacle
- `Laura Feature.unity` - Nur Gaze Person
- `PathTracking.unity` - Nur Path Tracking

---

## 1.7 Evaluation

### Ziel & Fragestellung

**Hauptziel:**  
Validierung der Benutzerfreundlichkeit und praktischen Anwendbarkeit der drei Kernfeatures im realen MR-Kontext.

**Spezifische Fragestellungen:**
1. **Smoke Obstacle Feature:** Wird die visuelle Warnung rechtzeitig wahrgenommen? Ist die Farbkodierung intuitiv verständlich?
2. **Gaze Person Feature:** Können Nutzer ohne Einweisung Personen durch Blickkontakt erkennen und Vitaldaten einsehen?
3. **Path Tracking Feature:** Ist die Pfadvisualisierung hilfreich für räumliche Orientierung?

**Hypothesen:**
- H1: Nutzer erkennen Hindernisse durch das Smoke-Feature früher als ohne Unterstützung
- H2: Gaze-Interaction ist intuitiver als Controller-basierte Auswahl
- H3: Die räumliche Pfadvisualisierung verbessert das Verständnis für zurückgelegte Wege

---

### Methode

**Testpersonen:** 4 Teilnehmer (2 mit VR-Erfahrung, 2 ohne VR-Erfahrung)

**Testmethode:**
- **Think-Aloud-Protokoll:** Nutzer verbalisieren ihre Gedanken während der Nutzung
- **Task-based Testing:** Spezifische Aufgaben für jedes Feature
- **Kurzer Fragebogen:** 5-Punkt Likert-Skala für Usability und Intuitivität

**Test-Setup:**
- **Gerät:** Meta Quest 3
- **Umgebung:** Wohnzimmer (ca. 20m²) mit Tisch, Stühlen und gescanntem Room Setup
- **Dauer:** Ca. 20 Minuten pro Person (insgesamt ~80 Minuten Testzeit)
- **Ablauf:**
  1. Kurze Einführung in MR (5 Min)
  2. Feature 1 Test - Smoke Obstacle (5 Min)
  3. Feature 2 Test - Gaze Person (5 Min)
  4. Feature 3 Test - Path Tracking (5 Min)
  5. Fragebogen & Feedback (5 Min)

**Testaufgaben:**
- **Task 1:** Bewege dich durch den Raum und achte auf visuelle Warnungen
- **Task 2:** Finde eine Person und erkenne ihre Vitaldaten
- **Task 3:** Laufe einen bestimmten Weg ab und beobachte die Pfadvisualisierung

---

### Ergebnisse

#### Feature 1: Smoke Obstacle Detection

**Was funktionierte gut:**
- Nutzen wurde von allen Nutzern sofort verstanden (4/4)
- Warn-Farbe und Effekt wurde als hilfreich empfunden (4/4)
- MRUK-Hinderniserkennung funktionierte zuverlässig bei gescannten Räumen

**Probleme:**
- Raucheffekt lag über den Hindernissen -> Wunsch, dass die Hindernis-Markierung über dem Raucheffekt liegt (3/4 Personen)
- Zu viele gleichzeitige Warnungen bei kleinen Räumen als überfordernd empfunden (2/4)

**Wichtigste Beobachtungen:**
- Nutzer mit VR-Erfahrung verstanden das Feature schneller
- Vorschlag: Audio-Feedback bei Annäherung an Hindernisse hinzufügen
- Die Frage, welche Technik und Sensoren in Zukunft dafür genutzt werden könnten kam auf
- Mittlere Usability-Bewertung: 3.8/5

#### Feature 2: Gaze Person Selection

**Was funktionierte gut:**
- Gaze-Interaction wurde intuitiv ohne Anleitung verwendet (4/4)
- Spatial Labels blieben stabil im Raum verankert
- Als "natürlichste" Interaktion bewertet (3/4 Personen)

**Probleme:**
- Label ist zu schnell verschwunden (Collider Box könnte grösser sein) (2/4)
- Verweildauer des Labels nach wegschauen wurde als zu kurz empfunden (3/4)
- Könnte bei vielen Personen im Raum verwirren

**Wichtigste Beobachtungen:**
- "Hands-free" als großer Vorteil genannt
- Mittlere Usability-Bewertung: 4.2/5 (höchste Bewertung!)

#### Feature 3: Path Tracking

**Was funktionierte gut:**
- 3D-Pfadvisualisierung als "beeindruckend" beschrieben (4/4)
- Distanzanzeige akkurat und gut lesbar
- Hilft bei Verständnis der eigenen Bewegung im Raum

**Probleme:**
- Pfadlinie bei komplexen Bewegungen schwer zu verfolgen (2/4)
- HUD manchmal im Weg (1/4)

**Wichtigste Beobachtungen:**
- Feature wurde als "nützlich für Navigation in großen Gebäuden" bewertet
- Mittlere Usability-Bewertung: 3.5/5

---

### Schlussfolgerungen

#### Was wir gelernt haben:

1. **Gaze-Interaction ist intuitivste MR-Interaktion**  
   Das Gaze Person Feature erhielt die höchste Bewertung und wurde am schnellsten verstanden. Dies bestätigt, dass natürliche Interaktionen in MR bevorzugt werden.

2. **Visuelle Feedbacks müssen kontrastreich sein**  
   Der Raucheffekt funktioniert bei schlechten Lichtverhältnissen gut, muss aber bei Tageslicht deutlicher sein.

3. **Audio-Feedback ist wichtig**  
   Alle Features würden von zusätzlichem Audio-Feedback profitieren, besonders bei Warnungen.

4. **Spatial Anchoring funktioniert zuverlässig**  
   Labels und Pfade blieben stabil im Raum verankert - keine technischen Probleme.

#### Was wir als Nächstes verbessern würden:

1. **Audio-Feedback System implementieren**
   - Warnton bei Hindernisannäherung (Smoke Feature)

2. **Adaptives Highlighting**
   - Smoke-Intensität automatisch an Umgebungshelligkeit anpassen
   - Nur nächstgelegene 3-5 Hindernisse highlighten (Reduzierung visueller Überladung)

3. **Personenerkennung Statt 3D Modell**
   - Echte Menschen erkennbar machen, anstelle von 3D Modell Workaround

4. **Performance-Optimierung**
   - Path Tracking für sehr lange Pfade optimieren
   - LOD-System für weit entfernte Labels

5. **Zusätzliche Features**
   - Sprachausgabe für Distanzwarnungen 
   - Haptic Feedback bei Controller-Nutzung

---

**Fazit der Evaluation:**  
Die drei Kernfeatures wurden erfolgreich validiert. Gaze-Interaction erwies sich als stärkste Komponente, während visuelle Feedbacks (Smoke, Path) noch Optimierungspotenzial bei verschiedenen Lichtverhältnissen haben. Die technische Umsetzung mit MRUK und Spatial Anchors funktionierte zuverlässig. Mit den umgesetzten Verbesserungen und geplanten nächsten Schritten könnte die Anwendung in realen Assistenz- und Navigationsszenarien eingesetzt werden.


## 1.8 Eigenleistung und Aufgabenteilung

### Eigenleistung
Alle Features wurden von der Gruppe selbst entwickelt:
- **Smoke Obstacle System** - Eigenentwicklung basierend auf MRUK API
- **Gaze Person Selection** - Eigenentwicklung mit XR Interaction Toolkit
- **Path Tracking System** - Vollständig eigenständige Implementierung

Verwendete SDKs und Packages wurden unverändert integriert (siehe 1.5).

### Aufgabenteilung

**Suhal:**
- Smoke Obstacle Feature
- MRUK Integration & Scene Understanding
- Obstacle Detection & Highlighting System
- Passthrough-Overlay-Effekte

- Trailer

**Laura:**
- Gaze Person Feature
- Gaze Raycasting-System
- Spatial Label-Platzierung
- UI/UX für Person-Labels

- Plakat

**Lynn:**
- Path Tracking Feature
- Spatial Anchor-Verwaltung
- PathVisualizer & HUD-System
- Testing & Integration

- Trailer

**Gemeinsam:**
- Konzeptentwicklung
- Feature-Integration in MainScene
- Testing & Bugfixing
- Evaluation
- Dokumentation

---

## 1.9 Bekannte Limitierungen


- MRUK Scene API erfordert vollständigen Room Setup auf Quest
- Personenerkennung müsste über Tags und/oder Verbindung mit anderen Masken passieren, evtl. auch durch Sensorik unterstützt, über die die MQ3(S) nicht verfügt
- Path Tracking-Linie kann bei sehr langen Pfaden Performance-Impact haben
- Smoke-Overlay-Effekt sollte noch unter die Hindernis-Outlines gelegt werden

---