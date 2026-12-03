---
description: Temps en classe pour faire l'examen formatif
---

import PartiePapier from '../../../code/examens/formatif_3_1p6/partie-papier.md';

# Examen Formatif 3

L'examen formatif a le même format que l'examen 3. Il porte surtout sur les fichiers, vus depuis l'examen 2 : l'écriture et l'ajout dans un fichier texte, la lecture d'un fichier texte et les fichiers CSV. Pour écrire vos programmes, vous aurez aussi besoin des notions précédentes : boucles, tableaux 1D et 2D, et fonctions.

| Partie | Contenu | Pointage | Temps suggéré |
| --- | --- | ---: | ---: |
| Papier | Trace d'exécution et questions de compréhension, **sans documentation** | 10 pts | 20 min |
| Question 1 | Écriture dans un fichier | 5 pts | 10 min |
| Question 2 | Lecture d'un fichier texte | 5 pts | 10 min |
| Question 3 | Lecture et écriture d'un fichier CSV | 10 pts | 25 min |
| Question 4 | Fichier CSV, tableau 2D et fonction | 10 pts | 25 min |

## Partie papier
Votre enseignant vous remet la partie papier en classe. Vous la remettez avant de commencer la partie sur ordinateur.

📄 [Télécharger la partie papier (Word)](pathname:///fichiers/420-1P6-A26-Formatif3-Partie-papier.docx)

<PartiePapier />

## Partie sur ordinateur

### Télécharger le projet de départ
Disponible ici 👇
<GithubDownload
  repo="1P6"
  folder="code/examens/formatif_3_1p6"
  label="📁 Examen Formatif 3" 
/>

Vous devez télécharger le .zip, puis l'extraire sur votre poste et **ouvrir le fichier `formatif_3_1p6.sln`** dans Visual Studio.

Les fichiers à lire sont déjà dans le dossier de chaque projet. Le chemin est fourni dans une constante (par exemple `"../../../dons.txt"`) : ne le modifiez pas.

### Extraits du projet de départ
#### 1. Écriture dans un fichier
<GHCode 
  repo="1P6" 
  filePath="code/examens/formatif_3_1p6/Q1_ecriture/Program.cs" 
  language="csharp" 
  startLine="8"
  endLine="47"  
  branch="main"
  trimLineStart="true"
  showLineNumber="true"
/>

#### 2. Lecture d'un fichier texte
<GHCode 
  repo="1P6" 
  filePath="code/examens/formatif_3_1p6/Q2_lecture/Program.cs" 
  language="csharp" 
  startLine="8"
  endLine="41"
  branch="main"
  trimLineStart="true"
  showLineNumber="true"
/>

#### 3. Lecture et écriture d'un fichier CSV
<GHCode 
  repo="1P6" 
  filePath="code/examens/formatif_3_1p6/Q3_csv/Program.cs" 
  language="csharp" 
  startLine="8"
  endLine="60"
  branch="main"
  trimLineStart="true"
  showLineNumber="true"
/>

#### 4. Fichier CSV, tableau 2D et fonction
<GHCode 
  repo="1P6" 
  filePath="code/examens/formatif_3_1p6/Q4_csv_2D/Program.cs" 
  language="csharp" 
  startLine="8"
  endLine="80"
  branch="main"
  trimLineStart="true"
  showLineNumber="true"
/>
