# Examen T1 - DAS - Ronald Lizarbe

Repositorio del Examen T1 del curso **Desarrollo de Aplicaciones con Software (DAS)** - UPN.

Contiene **dos aplicaciones**:

| Carpeta | Pregunta | Tecnología |
|---------|----------|------------|
| [`backend-tempus/`](backend-tempus) | 1.1 | Java + Spring Boot + H2 (API REST de empleados) |
| [`frontend-tempus/`](frontend-tempus) | 1.2 | ReactJS + Vite (visualiza los empleados) |
| [`T1_Lizarbe_Ronald/`](T1_Lizarbe_Ronald) | 3 y 4 | ASP.NET MVC Core + SQL Server (CRUD Distribuidor + pestañas) |

---

## Pregunta 1 y 2 - App de Empleados TEMPUS SAC

### Backend (Spring Boot + H2)
```bash
cd backend-tempus
mvn spring-boot:run
```
- API REST: `http://localhost:8080/api/empleados`
- Consola H2: `http://localhost:8080/h2-console` (JDBC URL: `jdbc:h2:mem:tempusdb`, user `sa`, sin contraseña)

Endpoints:
- `GET    /api/empleados` — lista todos
- `GET    /api/empleados/{id}` — uno por id
- `POST   /api/empleados` — registra `{ "nombres", "apellidos", "correo", "area" }`
- `PUT    /api/empleados/{id}` — actualiza
- `DELETE /api/empleados/{id}` — elimina

Ejemplo para ingresar un empleado con **curl** (o usar POSTMAN):
```bash
curl -X POST http://localhost:8080/api/empleados ^
  -H "Content-Type: application/json" ^
  -d "{\"nombres\":\"Ronald\",\"apellidos\":\"Lizarbe\",\"correo\":\"ronald@tempus.com\",\"area\":\"Sistemas\"}"
```

### Frontend (ReactJS + Vite)
```bash
cd frontend-tempus
npm install
npm run dev
```
- App: `http://localhost:5173` (solo **visualiza** los empleados consumiendo la API del backend).
- El backend debe estar ejecutándose primero.

---

## Pregunta 3 y 4 - App ASP.NET MVC Core (Distribuidor)

```bash
cd T1_Lizarbe_Ronald
dotnet run
```
- Base de datos: **SQL Server** `BD_lizarbe_ronald_T1` (se crea automáticamente con `EnsureCreated`).
- CRUD completo de **Distribuidor** con validaciones (incluye `AnioInicioOperacion` entre 1900 y 3000).
- 3 pestañas informativas: Distribuidores en el Perú, en el Mundo y Distribuidoras Tecnológicas (con títulos, párrafos, imágenes y videos reales).

> La cadena de conexión está en `appsettings.json` (por defecto usa `(localdb)\MSSQLLocalDB`).
> Ajústala si usa una instancia de SQL Server distinta.

---

## Autor
Ronald Lizarbe — UPN, 7.º ciclo.
