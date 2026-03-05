# 💼 AI CV Resume Screening System (.NET WPF)

A **desktop application built with .NET (C#) and WPF** that helps recruiters automatically analyze and filter candidate resumes.
The system uploads multiple CV files, extracts text from **PDF / DOCX**, matches candidate skills with company requirements, calculates a **resume score**, and highlights **Top Candidates** for faster recruitment decisions.

---

# 🚀 Features

### 📂 Upload Multiple CVs

* Supports **PDF and DOCX resumes**
* Upload multiple CVs at once

### 🧠 Smart Skill Matching

* Recruiters select required skills
* System scans resumes and finds matching skills

### 📊 Resume Scoring System

* Calculates candidate score based on skill matches
* Score displayed as percentage


### 👤 Candidate Profile View

* Double-click candidate to open profile view
* Displays:

  * Candidate Name
  * Skills
  * Score
  * Resume details


# 🖥️ Application Workflow

1️⃣ Recruiter selects **required skills**

2️⃣ Upload candidate CV files

3️⃣ System extracts resume text

4️⃣ Skill matching algorithm calculates score

5️⃣ Candidates displayed in result table

6️⃣ Double click candidate → **View profile**



# 🛠️ Technologies Used

* **.NET (C#)**
* **WPF Desktop Application**
* **PDF Parsing – iText7**
* **DOCX Parsing – OpenXML**
* **Regex Resume Parsing**
* **Skill Matching Algorithm**

---

# 📁 Project Structure

```
CVResumeScreeningApp
 ├ Models
 │   ├ CVModel.cs
 │   └ SkillModel.cs
 ├ Services
 │   ├ CVParserService.cs
 │   ├ SkillMatchingService.cs
 │   └ CandidateParserService.cs
 ├ MainWindow.xaml
 ├ MainWindow.xaml.cs
 ├ CandidateProfileWindow.xaml
 └ CandidateProfileWindow.xaml.cs
```

---

# ⚙️ Installation

### 1️⃣ Clone Repository

```bash
git clone https://github.com/920Rajitha/cv-resume-screening-system.git
```

### 2️⃣ Open Project

Open the solution in **Visual Studio**

### 3️⃣ Install Required NuGet Packages

```
itext7
DocumentFormat.OpenXml
```

# 📌 Future Improvements

* 🔹 AI based skill extraction
* 🔹 Resume ranking system
* 🔹 Experience detection
* 🔹 Email & phone number detection
* 🔹 LinkedIn profile detection
* 🔹 Export results to Excel
* 🔹 Resume analytics dashboard

---

# 🎯 Purpose

This project demonstrates how **automation and AI concepts** can help recruiters filter resumes efficiently and reduce manual screening effort.

---

# 👨‍💻 Author

**Rajitha**

Software Engineering Student
Interested in **.NET Development, AI Applications, and Automation Systems**

---

⭐ If you like this project, consider giving it a **star on GitHub**!
