# App Store API -

A mini backend API similar to Google Play Store / Apple App Store built with ASP.NET Core and Clean Architecture principles.



## Key Features & Use Cases

### User Management
- **Register User** - User registration with email validation
- **Get User Profile** - Retrieve user information

### Developer Management
- **Register Developer** - Developer account creation

### App Management
- **Publish App** - Developers can publish new apps
- **Update App Price** - Dynamic pricing updates
- **Feature App** - Mark apps as featured
- **Get Featured Apps** - Retrieve featured app listings
- **Get Top Rated Apps** - Query apps by rating

### Purchase System
- **Purchase App** - Buy apps with discount calculation
- **Refund Purchase** - 14-day refund policy enforcement
- **Purchase History** - User purchase tracking
- **Duplicate Purchase Prevention** - Business rule validation

### Review System
- **Add Review** - Users can review purchased apps (1-5 stars)
- **Get App Reviews** - Retrieve all reviews for an app
- **Auto Rating Calculation** - Aggregate rating updates

### Discount System
- **Friday Discount** - Automated 20% discount on apps > $10 every Friday
- **Get Apps On Sale** - Query discounted apps

##  Technologies

- **Framework**: ASP.NET Core 10.0
- **Language**: C# 13
- **ORM**: Entity Framework Core 10.0
- **Database**: SQLite (easy setup, no SQL Server required)
- **API Documentation**: Swagger/OpenAPI
- **Architecture**: Clean Architecture


### Steps

1. **Clone the repository**
```bash
cd appBazar
```

2. **Restore packages**
```bash
dotnet restore
```

3. **Run migrations** (already done)
```bash
dotnet ef database update --project Store.Infrastructure --startup-project Store.API
```

4. **Run the API**
```bash
dotnet run --project Store.API
```

5. **Access Swagger UI**
```
https://localhost:5001/swagger
```
