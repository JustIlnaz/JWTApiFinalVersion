using System.Text.RegularExpressions;

namespace authJWT.Service
{
    public static class CardValidator
    {
      

         
      
        public static bool IsValidExpiryDate(string expiryDate)
        {
            if (string.IsNullOrWhiteSpace(expiryDate))
                return false;

            // проверка формата MM/YY
            if (!Regex.IsMatch(expiryDate, @"^\d{2}/\d{2}$"))
                return false;

            var parts = expiryDate.Split('/');
            if (parts.Length != 2)
                return false;

            if (!int.TryParse(parts[0], out int month))
                return false;

            // месяц должен быть от 1 до 12
            return month >= 1 && month <= 12;
        }

        public static bool IsValidCVC(string cvc)
        {
            if (string.IsNullOrWhiteSpace(cvc))
                return false;

            // CVV длина от 3 до 4
            return Regex.IsMatch(cvc, @"^\d{3,4}$");
        }
    }
}


