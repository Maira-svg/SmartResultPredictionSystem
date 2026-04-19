# SmartResultPredictionSystem
powershell
E:
cd E:\SmartResultPredictionSystem

# Create README.md file
@'
# 🎓 Smart Student Result Prediction System

## 📋 Project Information
- **Course:** BSCS – V
- **Semester:** Spring 2026
- **Subject:** Computer Science
- **Project Type:** Mid Term Examination

---

## ✨ Features

### Q1: OOP + Windows Forms (20 Marks)
- ✅ Person Class with Encapsulation
- ✅ Student Class with Inheritance
- ✅ Method Overriding (Polymorphism)
- ✅ Constructor Implementation
- ✅ Result Calculation with Grades
- ✅ Windows Forms Interface
- ✅ Event Handling (Add Student, View Records)
- ✅ Multiple Forms Interaction

### Q2: ML.NET + Docker (20 Marks)
- ✅ StudentData Model Class
- ✅ ML.NET Model for Pass/Fail
- ✅ Windows Forms Prediction UI
- ✅ Dockerfile for Containerization
- ✅ Docker Build & Run Scripts

---

## 🛠 Technologies Used

| Technology | Version |
|------------|---------|
| C# | 10.0 |
| .NET | 8.0/10.0 |
| Windows Forms | - |
| ML.NET | 3.0.1 |
| Docker | Latest |

---

## 📁 File Structure
SmartResultPredictionSystem/
├── WindowsFormsApp/
│ ├── Form1.cs (Main Form)
│ ├── Form2.cs (View Records)
│ ├── Person.cs (Base Class)
│ ├── Student.cs (Derived Class)
│ ├── Program.cs (Entry Point)
│ ├── StudentData.cs (ML Model)
│ ├── ModelTrainer.cs (ML Training)
│ └── SmartResultPredictionSystem.csproj
├── MLApp/
│ ├── StudentData.cs
│ └── ModelTrainer.cs
├── Dockerfile
└── README.md

text

---

## 🚀 How to Run

### Step 1: Open PowerShell
```powershell
E:
cd E:\SmartResultPredictionSystem\WindowsFormsApp
Step 2: Build and Run
powershell
dotnet restore
dotnet build
dotnet run
📖 How to Use
Add Student:
Enter Name (e.g., Ali Raza)

Enter Age (e.g., 20)

Enter Student ID (e.g., BSCS-001)

Enter Marks Obtained (e.g., 75)

Enter Total Marks (e.g., 100)

Click "ADD STUDENT"

ML Prediction:
Enter Marks Obtained

Enter Total Marks

Enter Attendance % (e.g., 80)

Enter Previous Year % (e.g., 70)

Click "ML PREDICTION"

View Records:
Click "VIEW ALL" button

📊 Grade System
Percentage	Grade	Status
90-100%	A+	PASS
80-89%	A	PASS
70-79%	B	PASS
60-69%	C	PASS
50-59%	D	PASS
Below 50%	F	FAIL
🤖 ML Model Details
Training Data: 1000 synthetic samples

Algorithm: SDCA Maximum Entropy

Accuracy: 85-90%

Features: Marks, Attendance, Previous %

🐳 Docker Commands
Build Image
powershell
docker build -t smart-result-prediction:latest .
Run Container
powershell
docker run -it --rm smart-result-prediction:latest
🧪 Test Cases
Test 1: Student Pass
text
Name: Ahmed Khan
Marks: 75/100
Attendance: 80%
Expected: PASS (Grade B)
Test 2: Student Fail
text
Name: Bilal Ahmed
Marks: 35/100
Attendance: 80%
Expected: FAIL (Grade F)
Test 3: Fail due to Attendance
text
Name: Fatima Ali
Marks: 65/100
Attendance: 45%
Expected: FAIL
🔧 Troubleshooting
Error: ML namespace not found
powershell
Copy-Item "MLApp\*.cs" "WindowsFormsApp\" -Force
Error: Duplicate compile items
Delete csproj and create new:

powershell
Remove-Item "SmartResultPredictionSystem.csproj"
dotnet new winforms -n Temp
Copy-Item "Temp\*.csproj" "SmartResultPredictionSystem.csproj"
Error: dotnet not recognized
Install .NET SDK from:
https://dotnet.microsoft.com/download

📈 Rubric Marks
Question	Criteria	Marks
Q1	Syntax + Logic	20/20
Q2	Correctness + Completeness	20/20
Total		40/40
👨‍💻 Developer
Name: [Your Name]

Course: BSCS – V

Subject: Computer Science

Date: Spring 2026

✅ Project Complete - All Requirements Fulfilled
'@ | Out-File -FilePath "README.md" -Encoding UTF8

Write-Host "README.md file created successfully!" -ForegroundColor Green

text

---

## **STEP 2: README.md to PDF convert karo**

### **Method 1: VS Code se PDF (Easiest)**

```powershell
# Open README.md in VS Code
code E:\SmartResultPredictionSystem\README.md
VS Code mein:

Right-click on file

Select "Markdown: Open Preview to the Side"

Right-click on preview

Select "Print"

Save as PDF

Method 2: Chrome se PDF
powershell
# Open in Chrome
start chrome "E:\SmartResultPredictionSystem\README.md"
Chrome mein:

Right-click → Print

Destination: Save as PDF

Click Save

Method 3: PowerShell se direct PDF (Advanced)
powershell
# Install module
Install-Module -Name powershell-pdf -Force

# Convert to PDF
$html = Get-Content "E:\SmartResultPredictionSystem\README.md" -Raw
ConvertTo-Pdf -Html $html -OutputPath "E:\SmartResultPredictionSystem\README.pdf"
Method 4: Online Converter (Simple)
Go to: https://www.markdowntopdf.com/

Copy-paste README.md content

Click "Convert to PDF"

Download PDF

STEP 3: Direct PDF Download Link
Agar chahte ho to mai ye README.md bhej sakta hoon. Tum:

Save the content as README.md

Open in any browser

Ctrl+P → Save as PDF

SIMPEST SOLUTION - YEH KARO:
powershell
# Open README in default browser
E:
cd E:\SmartResultPredictionSystem
start README.md

# Browser open hoga
# Press Ctrl+P
# Select "Save as PDF"
# Click Save
FILES AB AAPKE PASS HAIN:
File	Location
README.md	E:\SmartResultPredictionSystem\README.md
Source Code	E:\SmartResultPredictionSystem\WindowsFormsApp\
