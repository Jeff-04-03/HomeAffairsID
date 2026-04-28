using System;

namespace HomeAffairsID
{
    public class CitizenProfile
    {
        // Properties
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; private set; }         // calculated, not set externally
        public string CitizenshipStatus { get; set; }

        // Constructor
        public CitizenProfile(string name, string idNumber, string citizenship)
        {
            FullName = name;
            IDNumber = idNumber;
            CitizenshipStatus = citizenship;
            Age = CalculateAge();   // auto-calculate on creation
        }

        // ── AGE CALCULATION ────────────────────────────────────────
        // South African ID format: YYMMDD GSSS CAZ (13 digits)
        // First 6 digits = birth date in YYMMDD format
        // Example: 900627 → born 27 June 1990
        private int CalculateAge()
        {
            if (IDNumber.Length < 6) return 0;

            // Extract YY, MM, DD from first 6 characters
            int yy = int.Parse(IDNumber.Substring(0, 2));
            int mm = int.Parse(IDNumber.Substring(2, 2));
            int dd = int.Parse(IDNumber.Substring(4, 2));

            // Determine full year:
            // If yy > current 2-digit year → born in 1900s
            // If yy <= current 2-digit year → born in 2000s
            int currentYY = DateTime.Now.Year % 100;  // e.g. 2026 % 100 = 26
            int fullYear = (yy > currentYY) ? 1900 + yy : 2000 + yy;

            DateTime birthDate = new DateTime(fullYear, mm, dd);
            int age = DateTime.Now.Year - birthDate.Year;

            // Subtract 1 if birthday hasn't happened yet this year
            if (DateTime.Now < birthDate.AddYears(age))
                age--;

            return age;
        }

        // ── VALIDATE ID ───────────────────────────────────────────
        // Returns a human-readable message about whether the ID is valid
        public string ValidateID()
        {
            // Check 1: Must be exactly 13 characters
            if (IDNumber.Length != 13)
                return "Invalid ID: Must be exactly 13 digits.";

            // Check 2: Must be all digits (no letters or spaces)
            foreach (char c in IDNumber)
            {
                if (!char.IsDigit(c))
                    return "Invalid ID: ID number must be numeric only.";
            }

            // Check 3: Age must be sensible (0–120 years old)
            if (Age < 0 || Age > 120)
                return "Invalid ID: Age calculated is out of range.";

            // All checks passed!
            return $"Valid ID. Citizen is {Age} years old.";
        }
    }
}
