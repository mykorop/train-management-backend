# Train Component Management API

A .NET 8 microservice API for managing train components with MySQL database.

The API available at `http://localhost:5000`

Run migrations:
   ```bash
   dotnet ef migrations add InitialCreate --project src/TrainComponentManagement.Infrastructure --startup-project src/TrainComponentManagement.API
   dotnet ef database update --project src/TrainComponentManagement.Infrastructure --startup-project src/TrainComponentManagement.API
   ```
Run the API:
   ```bash
   dotnet run --project src/TrainComponentManagement.API
   ```

## API Endpoints

- `GET /api/components` - Get paginated list of components
- `POST /api/components` - Create a new component
- `PUT /api/components/{id}` - Update a component
- `POST /api/components/{id}/quantity` - Assign quantity to a component
- `DELETE /api/components/{id}` - Delete a component

