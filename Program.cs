using System.Xml.Linq;
using System;
using System.Collections.Generic;
namespace HMS_OOP_Version
{
    internal class Program
    {
        //global data storage ( program class level )
        static List<Patient> patients = new List<Patient>();//list of object  patients 
        static List<Doctor> doctors = new List<Doctor>();//list of object doctors
        static List<Department> departments = new List<Department>();//list of object  departments


        //helping functions
        static public void seed()
        {
            patients.Add(new Patient("Ali Hassan", "flu", "General", "O+"));//seed data for patient 1
            patients.Add(new Patient("Sara Ahmed", "flu", "Orthopedics", "A-"));//seed data for patient 2
            patients.Add(new Patient("Omar Khalid", "diabetes", "Cardiology", "B+"));//seed data for patient 3

            doctors.Add(new Doctor("dr. Noor", 5));//seed data for doctor 1
            doctors.Add(new Doctor("dr. Salem", 3));//seed data for doctor 2
            doctors.Add(new Doctor("dr. Hana", 8));//seed data for doctor 3

            departments.Add(new Department("Cardiology"));//seed data for department 1
            departments.Add(new Department("General"));//seed data foe department 2
            departments.Add(new Department("Orthopedics"));//seed data for department 3

        
        }
        static public void displayMenue()


        {
            Console.WriteLine("===== Healthcare Management System =====");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("1.  Register New Patient");
            Console.WriteLine("2.  Admit Patient");
            Console.WriteLine("3.  Discharge Patient");
            Console.WriteLine("4.  Search Patient");
            Console.WriteLine("5.  List All Admitted Patients");
            Console.WriteLine("6.  Transfer Patient to Another Doctor");
            Console.WriteLine("7.  View Most Visited Patients");
            Console.WriteLine("8.  Search Patients by Department");
            Console.WriteLine("9.  Billing Report");
            Console.WriteLine("10. Add Doctor");
            Console.WriteLine("11. Doctor Salary Report");
            Console.WriteLine("12. Exit");


        }
        // system functions
        public static void RegisterPatient()
        {
            Console.WriteLine("Enter patient name: ");
            string name = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the diagnose: ");
            string diagnose = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the department: ");
            string department = Console.ReadLine().ToLower();

            Console.WriteLine("Enter the blood type: ");
            string blood = Console.ReadLine().ToUpper();


            patients.Add(new Patient(name, diagnose, department, blood));

          
                Console.WriteLine("Patient registered successfully. " );
      


        }
        public static void PrintPatientInformation(Patient p)
        {
            p.PrintInformation();
            //  patients[0].PrintInformation();
        }
        public static void AdmitPatient()
        {
            Console.Write("Enter patient name: ");
            string name = Console.ReadLine();

            Patient patient = SearchPatient(name);

            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return;
            }

            if (patient.isAdmitted)
            {
                Console.WriteLine("Patient is already admitted under " + patient.assignedDoctor);
                return;
            }

            // Doctor input
            Console.Write("Doctor Name: ");
            string doctorInput = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(doctorInput))
            {
                doctorInput = 
                    doctorInput.ToLower();
            }

            Doctor doctor = null;

            foreach (Doctor d in doctors)
            {
                if (d.doctorName.Equals(doctorInput, StringComparison.OrdinalIgnoreCase))
                {
                    doctor = d;
                    break;
                }
            }

            if (doctor == null)
            {
                Console.WriteLine("Doctor not found. Please register doctor first.");
                return;
            }

            if (doctor.availableSlots <= 0)
            {
                Console.WriteLine("Dr. " + doctor.doctorName + " has no available slots.");
                return;
            }

            // Date input
            Console.Write("Enter admission date: ");
            DateTime admissionDate;

            if (!DateTime.TryParse(Console.ReadLine(), out admissionDate))
            {
                Console.WriteLine("Invalid date. Using today.");
                admissionDate = DateTime.Now;
            }

            // finall call
            patient.Admit(doctor, admissionDate);
        }
        
        public static void DischargePatient()
        {
            Console.WriteLine("Enter patient Name:");
            string dischargeName = Console.ReadLine();

            Patient dischargeResult = SearchPatient(dischargeName);

            if (dischargeResult == null)
            {
                Console.WriteLine("Patient not found");
            }
            else
            {
                dischargeResult.Discharge(doctors);
                Console.WriteLine("Patient discharged successfully.");
            }
        }
        public static Patient SearchPatient(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            foreach (Patient p in patients)
            {
                if (p.name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return p;
                }
            }
            return null;
        }
        public static void ShowAllAdmittedPatients()
        {
            bool found = false;

            foreach (Patient p in patients)
            {
                if (p.isAdmitted)
                {
                    p.PrintInformation();

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No patients currently admitted.");
            }
        }
        public static void TransferPatientsToNewDoctor(string currentDoctor, string newDoctor)
        {
            if (string.IsNullOrWhiteSpace(currentDoctor) || string.IsNullOrWhiteSpace(newDoctor))
            {
                Console.WriteLine("Doctor names cannot be empty.");
                return;
            }

            // normalize (simple trim + lowercase)
            string currentInput = currentDoctor.Trim().ToLower();
            string newInput = newDoctor.Trim().ToLower();

            if (currentInput == newInput)
            {
                Console.WriteLine("The names of current and new doctors must be different.");
                return;
            }

            // find doctors
            Doctor oldDoc = null;
            Doctor newDoc = null;

            foreach (Doctor d in doctors)
            {
                if (d.doctorName.ToLower() == currentInput)
                    oldDoc = d;

                if (d.doctorName.ToLower() == newInput)
                    newDoc = d;
            }

            if (newDoc == null)
            {
                Console.WriteLine("New doctor does not exist.");
                return;
            }

            int transferCount = 0;

            foreach (Patient p in patients)
            {
                if (p.isAdmitted &&
                    !string.IsNullOrEmpty(p.assignedDoctor) &&
                    p.assignedDoctor.ToLower() == currentInput)
                {
                    // check slot before transfer
                    if (newDoc.availableSlots <= 0)
                    {
                        Console.WriteLine("No available slots for " + newDoc.doctorName);
                        break;
                    }

                    // transfer
                    p.assignedDoctor = newDoc.doctorName;

                    // update counts
                    newDoc.availableSlots--;
                    newDoc.visitCount++;

                    if (oldDoc != null)
                        oldDoc.availableSlots++;

                    transferCount++;

                    Console.WriteLine("Patient " + p.name +
                                      " transferred to " + newDoc.doctorName +
                                      " | Last visit: " + p.lastVisitDate);
                }
            }

            if (transferCount > 0)
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("Total patients transferred: " + transferCount);
            }
            else
            {
                Console.WriteLine("No admitted patients found under this doctor.");
            }
        }
        public static void ShowMostVisitedAdmittedPatient()
        {
            Patient topPatient = null;
            int maxVisits = -1;

            foreach (Patient p in patients)
            {
                if (!p.isAdmitted)
                    continue;

                if (p.visitCount > maxVisits)
                {
                    maxVisits = p.visitCount;
                    topPatient = p;
                }
            }

            if (topPatient != null)
            {
                Console.WriteLine("Admitted Patient with Highest Visit Count:");
                Console.WriteLine("----------------------------------------");
                topPatient.PrintInformation();
                Console.WriteLine("Visit Count: " + topPatient.visitCount);
            }
            else
            {
                Console.WriteLine("No patients currently admitted.");
            }
        }
        //public static void ShowPatientsByDepartment(string depName)
        //{
        //    if (string.IsNullOrWhiteSpace(depName))
        //    {
        //        Console.WriteLine("Department name is not set.");
        //        return;
        //    }

        //    bool deptFound = false;

        //    Console.WriteLine("Patients in department '" + depName.ToUpper() + "':");
        //    Console.WriteLine("----------------------------------------");

        //    foreach (Patient p in patients)
        //    {
        //        if (p == null)
        //            continue;

        //        if (!string.IsNullOrEmpty(p.department) &&
        //            p.department.ToLower().Contains(depName.ToLower()))
        //        {
        //            deptFound = true;

        //            string status = p.isAdmitted ? "Admitted" : "Not Admitted";

        //            string displayDiagnosis = string.IsNullOrEmpty(p.diagnosis)
        //                ? "N/A"
        //                : (p.diagnosis.Length > 15
        //                    ? p.diagnosis.Substring(0, 15) + "..."
        //                    : p.diagnosis);

        //            Console.WriteLine("ID: " + p.patientID +
        //                              " | Name: " + p.name +
        //                              " | Diagnosis: " + displayDiagnosis +
        //                              " | Status: " + status +
        //                              " | Blood Type: " + p.bloodType);
        //        }
        //    }

        //    if (!deptFound)
        //    {
        //        Console.WriteLine("No patients found in this department.");
        //    }
        //}

        public static void ShowPatientBillingSummary(Patient patient)
        {
            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return;
            }

            Console.WriteLine("----------------------------------------");

            Console.WriteLine("Billing Summary for: " + patient.name);
            Console.WriteLine("Billing Amount: " + patient.billingAmount.ToString("0.00") + " OMR");
            Console.WriteLine("Last Visit Date: " + patient.lastVisitDate);
            Console.WriteLine("Total Days in Hospital: " + patient.daysInHospital);

            Console.WriteLine("----------------------------------------");
        }
        public static void ApplyBillingDiscount(Patient patient)
        {
            Console.Write("Apply discount? (yes/no): ");
            if (Console.ReadLine()?.Trim().ToLower() == "yes")
            {
                Console.Write("Enter discount percentage: ");

                if (double.TryParse(Console.ReadLine(), out double discount) &&
                    discount > 0 && discount <= 100)
                {
                    double discountAmount = patient.billingAmount * (discount / 100);
                    patient.billingAmount -= discountAmount;

                    Console.WriteLine("Discount applied. New billing amount: " +
                                      patient.billingAmount.ToString("0.00") + " OMR");
                }
                else
                {
                    Console.WriteLine("Invalid discount.");
                }
            }
        }

        public static void RegisterDoctor()
        {
            Console.WriteLine("Enter Doctor name: ");
            string Dname = Console.ReadLine();

            Console.WriteLine("Enter availableSlots: ");

            if (!int.TryParse(Console.ReadLine(), out int availableSlot) || availableSlot <= 0)
            {
                Console.WriteLine("Invalid slots.");
                return;
            }

            doctors.Add(new Doctor(Dname, availableSlot));
           
       
                Console.WriteLine(" Doctor registered successfully.");
        
        }
        public static void GenerateDoctorSalaryReport()
        {
            if (doctors.Count == 0)
            {
                Console.WriteLine("No doctors registered in the system.");
                return;
            }

            Console.WriteLine("Doctor Salary Report:");
            Console.WriteLine("----------------------------------------");

            double highestSalary = 0;
            double lowestSalary = double.MaxValue;
            double totalSalary = 0;

            Doctor highestDoctor = null;
            Doctor lowestDoctor = null;

            foreach (Doctor d in doctors)
            {
                double salary = d.GetSalary();

                Console.WriteLine("Doctor Name: " + d.doctorName);
                Console.WriteLine("Salary: " + salary.ToString("0.00") + " OMR");
                Console.WriteLine("----------------------------------------");

                totalSalary += salary;

                if (salary > highestSalary)
                {
                    highestSalary = salary;
                    highestDoctor = d;
                }

                if (salary < lowestSalary)
                {
                    lowestSalary = salary;
                    lowestDoctor = d;
                }
            }

            Console.WriteLine("Summary:");
            Console.WriteLine("Total Doctors: " + doctors.Count);
            Console.WriteLine("Average Salary: " + (totalSalary / doctors.Count).ToString("0.00") + " OMR");

            if (highestDoctor != null)
                Console.WriteLine("Highest Salary: " + highestDoctor.doctorName + " (" + highestSalary.ToString("0.00") + " OMR)");

            if (lowestDoctor != null)
                Console.WriteLine("Lowest Salary: " + lowestDoctor.doctorName + " (" + lowestSalary.ToString("0.00") + " OMR)");
        }
        static public bool ConfirmExit()
        {
            Console.WriteLine("Are you sure you want to exit? (yes/no)");
            string confirm = Console.ReadLine()?.Trim().ToLower();

            if (confirm == "yes")
            {
                Console.WriteLine("Exiting system...");
                Console.WriteLine("Thank you for using the Healthcare Management System!");
                Console.WriteLine("----------------------------------------");
                return true; // user confirmed exit
            }
            else
            {
                Console.WriteLine("Exit cancelled. Returning to menu...");
                return false; // user canceled exit
            }

        }
     /// <summary>
     /// ///Main Method/////////////////////////////////////////////////////
     /// </summary>
     /// <param name="args"></param>
        static void Main(string[] args)


        {
            // call seed function
            seed();

            bool exit = false;

            while (!exit)
            {
                displayMenue();

                int option;

                Console.Write("Choose option: ");

                // safe input handling
                if (!int.TryParse(Console.ReadLine(), out option))
                {
                    Console.WriteLine("Invalid input. Please enter a number from 1 to 12.");
                    continue;
                }

                //oprtaional functions
                switch (option)
                {
                    case 1: // Register Patient
                        RegisterPatient();
                        break;

                    case 2: // Admit Patient
                        AdmitPatient();
                        break;

                    case 3: // Discharge Patient
                        DischargePatient();
                        break;

                    case 4: // Search patient
                        Console.Write("Enter patient name: ");
                        string searchName = Console.ReadLine();

                        Patient searchResult = SearchPatient(searchName);

                        if (searchResult == null)
                        {
                            Console.WriteLine("Patient not found");
                        }
                        else
                        {
                            PrintPatientInformation(searchResult);
                        }
                        break;

                    case 5: // Show Admitted Patients
                        ShowAllAdmittedPatients();
                        break;

                    case 6://transfer current doctor to new doctor
            
                        Console.Write("Enter current doctor name: ");
                        string current = Console.ReadLine();

                        Console.Write("Enter new doctor name: ");
                        string newDoc = Console.ReadLine();

                        TransferPatientsToNewDoctor(current, newDoc);
                        break;
                    

                    case 7: // Show Most Visited Admitted Patient
                        ShowMostVisitedAdmittedPatient();
                        break;

                    case 8: // Show Patients By Department

                        Console.Write("Enter department name: ");
                        string deptName = Console.ReadLine().Trim().ToLower();

                        Department selectedDept = null;

                        foreach (Department d in departments)
                        {
                            if (d.DepartmentName.Contains(deptName)) 
                            {
                                selectedDept = d;
                                break;
                            }
                        }

                        if (selectedDept == null)
                        {
                            Console.WriteLine("Department not found.");
                        }
                        else
                        {
                            selectedDept.ShowPatients(patients);
                        }
                        break;

                    case 9: // Show Patient Billing Summary
                        Console.WriteLine("Billing Report:");
                        Console.WriteLine("1. System-wide total");
                        Console.WriteLine("2. Individual patient");
                        Console.Write("Choose option: ");

                        if (!int.TryParse(Console.ReadLine(), out int billingOption) ||
                            (billingOption != 1 && billingOption != 2))
                        {
                            Console.WriteLine("Invalid input. Please enter 1 or 2.");
                            break;
                        }

                        if (billingOption == 1)
                        {
                            //  System-wide total
                            double totalBilling = 0;

                            foreach (Patient p in patients)
                            {
                                totalBilling += p.billingAmount;
                            }

                            Console.WriteLine("----------------------------------------");
                            Console.WriteLine("Total billing collected: " +
                                              totalBilling.ToString("0.00") + " OMR");
                        }
                        else
                        {
                            // Individual patient
                            Console.Write("Enter Patient Name: ");
                            string input = Console.ReadLine()?.Trim();

                            Patient patient = SearchPatient(input);

                            if (patient == null)
                            {
                                Console.WriteLine("Patient not found.");
                            }
                            else
                            {
                                ShowPatientBillingSummary(patient);

                                // OPTIONAL: apply discount
                                ApplyBillingDiscount(patient);
                            }
                        }
                        break;
             

                    case 10: // Register Doctor
                        RegisterDoctor();
                        break;

                    case 11: // Doctor Salary Report
                        GenerateDoctorSalaryReport();
                        break;

                    case 12: // Exit
                        if (ConfirmExit())
                        {
                            exit = true;
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please choose between 1 and 12.");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }


        }
    }

    class Patient
    {
        //attributes
        public string name;
        public string patientID;
        public string diagnosis;
        public string department;
        public string bloodType;
        public bool isAdmitted;
        public string assignedDoctor;
        public int visitCount;
        public double billingAmount;
        public DateTime lastVisitDate;
        public DateTime lastDischargeDate;
        public int daysInHospital;

        public static int patientCount = 0;

        //methods
        // create patient ( constructor ) with default values
        public Patient()
        {

        }
        // create patient ( constructor ) with input 
        public Patient(string name, string diagnose, string department, string bloodType)
        {

            this.name = name;
            this.diagnosis = diagnose.ToLower();
            this.department = department.Trim().ToLower();
            this.bloodType = bloodType.ToUpper();

            isAdmitted = false;
            assignedDoctor = "";
            lastVisitDate = DateTime.MinValue;
            lastDischargeDate = DateTime.MinValue;

            visitCount = 0;
            billingAmount = 0.0;
            daysInHospital = 0;

            patientID = "P" + patientCount;

            patientCount++;

            
        }

        public void PrintInformation()
        {
            Console.WriteLine("Patient Details:");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Name :" + name);

            Console.WriteLine("ID :" + patientID);

            Console.WriteLine("Diagnose :" + diagnosis);

            Console.WriteLine("Department :" + department);

            Console.WriteLine("Assigned Doctor :" + assignedDoctor);

            Console.WriteLine("----------------------------------------");
        }
        public void Admit(Doctor doctor, DateTime admissionDate)
        {
            if (isAdmitted)
            {
                Console.WriteLine("Patient is already admitted under " + assignedDoctor);
                return;
            }

            isAdmitted = true;
            assignedDoctor = doctor.doctorName;

            visitCount++;
            lastVisitDate = admissionDate;

            // update doctor
            doctor.availableSlots--;
            doctor.visitCount++;

            Console.WriteLine("Patient admitted successfully and assigned to " + doctor.doctorName);

            Console.WriteLine("Dr. " + doctor.doctorName +
                              " now has " + doctor.availableSlots + " slot(s) remaining.");

            if (visitCount > 1)
            {
                Console.WriteLine("This patient has been admitted " + visitCount +
                                  " times. Last admission date: " +
                                  admissionDate.ToString("yyyy-MM-dd HH:mm"));
            }
            else
            {
                Console.WriteLine("This is the first time.");
            }
        }

        public void Discharge(List<Doctor> doctors)
        {
            if (!isAdmitted)
            {
                Console.WriteLine("Patient is not currently admitted.");
                return;
            }

            double visitCharges = 0;

            // Discharge date
            Console.Write("Enter the discharge date: ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dischargeDate))
            {
                Console.WriteLine("Invalid date. Using today's date.");
                dischargeDate = DateTime.Now;
            }

            lastDischargeDate = dischargeDate;

            // Days in hospital
            Console.Write("Enter number of days: ");
            if (int.TryParse(Console.ReadLine(), out int day) && day > 0)
                daysInHospital += day;
            else
                Console.WriteLine("Invalid days. Skipped.");

            // Consultation fee
            Console.Write("Consultation fee? (yes/no): ");
            if (Console.ReadLine()?.Trim().ToLower() == "yes")
            {
                Console.Write("Enter fee amount: ");
                if (double.TryParse(Console.ReadLine(), out double fee) && fee > 0)
                {
                    billingAmount += fee;
                    visitCharges += fee;
                }
            }

            // Medication
            Console.Write("Medication charges? (yes/no): ");
            if (Console.ReadLine()?.Trim().ToLower() == "yes")
            {
                Console.Write("Enter medication amount: ");
                if (double.TryParse(Console.ReadLine(), out double meds) && meds > 0)
                {
                    billingAmount += meds;
                    visitCharges += meds;
                }
            }

            // Restore doctor slot
            Doctor doctor = null;

            foreach (Doctor d in doctors)
            {
                if (d.doctorName.Equals(assignedDoctor, StringComparison.OrdinalIgnoreCase))
                {
                    doctor = d;
                    break;
                }
            }

            if (doctor != null)
            {
                doctor.availableSlots++;

                Console.WriteLine("Dr. " + doctor.doctorName +
                                  " now has " + doctor.availableSlots + " slot(s) available.");
            }

            // Summary
            Console.WriteLine("----------------------------------------");

            if (visitCharges > 0)
                Console.WriteLine("Total charges added: " + visitCharges.ToString("0.00") + " OMR");
            else
                Console.WriteLine("No charges recorded.");

            // Final discharge
            isAdmitted = false;
            assignedDoctor = "";

            Console.WriteLine("Patient discharged successfully!");
        }
    }
    
    //class doctor
    class Doctor
    {
        public string doctorName;
        public int availableSlots;
        public int visitCount;
        public static int doctorcount = 0;

        public double salary;


        //Metods
        public Doctor()
        {

        }
        public Doctor(string doctorName, int availableSlots)
        {

            this.doctorName = doctorName.ToLower();
            this.availableSlots = availableSlots;
            this.visitCount = 0;

            this.salary = availableSlots * 50;


            doctorcount++;
            
        }
        public double GetSalary()
        {
            return 300 + (visitCount * 15);
        }


    }

    //class department
    class Department
    {
        public string DepartmentName;





        //Mehtod
        public Department()
        {

        }
        public Department(string DepartmentName)
        {
            this.DepartmentName = DepartmentName.Trim().ToLower();
        }
     
           

            //  Show patients for THIS department
           public void ShowPatients(List<Patient> patients)
{
    if (patients == null || patients.Count == 0)
    {
        Console.WriteLine("No patients available.");
        return;
    }

    bool found = false;

    Console.WriteLine("Patients in Department: " + DepartmentName.ToUpper());
    Console.WriteLine("----------------------------------------");

    foreach (Patient p in patients)
    {
        if (p == null) continue;

        if (!string.IsNullOrEmpty(p.department) &&
            p.department.Trim().ToLower() == DepartmentName.Trim().ToLower())
        {
            found = true;

            string status = p.isAdmitted ? "Admitted" : "Not Admitted";

            Console.WriteLine("ID: " + p.patientID +
                              " | Name: " + p.name +
                              " | Diagnosis: " + p.diagnosis +
                              " | Status: " + status +
                              " | Blood Type: " + p.bloodType);
        }
    }

    if (!found)
    {
        Console.WriteLine("No patients found in this department.");
    }
}
        }


    }



    
      



