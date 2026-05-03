1. Dane logowania.
   Można również użyć Swaggerze aby otrzymać token:
   
   # Administrator
   POST /api/v1/auth/login
   {
      "email": "admin@example.com",
      "password": "Admin1234!"
   }

   # Użytkownik
   POST /api/v1/auth/login
   {
      "email": "jan.kowalski@example.com",
      "password": "User1234!"
   }

   ... skopiuj token → kliknij Authorize → wklej Bearer <token>.