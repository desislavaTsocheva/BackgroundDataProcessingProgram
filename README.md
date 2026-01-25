# Demographic Data REST WebService

A robust backend solution built with **C#** and **ASP.NET Core 8.0** designed to fetch, process, and serve demographic data. The system features automated background synchronization, efficient data caching, and containerization support.

---

## 🛠 Technology Stack & Justification

* **ASP.NET Core 8.0 (Web API):** Chosen for its high performance and built-in support for scalable web services and background tasks.
* **BackgroundService:** Utilized for non-blocking background processing to ensure data remains current without interrupting the main service flow.
* **SQLite & Entity Framework Core:** Used SQLite for its portability and high read-performance. EF Core was implemented using the **Code-First** approach to ensure the code is maintainable and self-documenting.
* **xUnit:** Integrated for unit testing to guarantee the accuracy of mathematical data processing.

---

## ⚙️ Key Features & Implementation

### 1. Background Processing
The service leverages the `BackgroundService` class to periodically execute data updates. By using `Task.Delay`, the system ensures a controlled execution interval, maintaining data freshness as per requirements.

### 2. Data Processing & Algorithms
* **LINQ:** Used to transform raw data into summarized statistics. Specifically, `GroupBy` is used for unique state identification and `Sum` for calculating total populations.
* **Asynchronous Communication:** `HttpClient` is used for non-blocking network requests to the Esri API, while `System.Text.Json` handles the deserialization.
* **Property Mapping:** The `JsonPropertyName` attribute is used to map inconsistent external JSON keys to clean C# naming conventions.

### 3. Optimization & Reliability
* **In-Memory Caching:** Implemented via `IMemoryCache` to reduce database hits and provide near-instant response times for frequent queries.
* **Error Handling:** Built-in mechanisms handle exceptions and `Nullable` types (`int?`), ensuring the application remains stable during network flickers or missing data.
* **Health Checks:** A dedicated `/health` endpoint allows for real-time monitoring of the application's heartbeat and database connectivity.

---

## 📡 API Reference

### Get Demographics
Fetches processed demographic data from the local repository.

* **Endpoint:** `GET /api/demographics`
* **Parameters:** * `state` (optional): Filter by a specific state name.
* **Logic:** The API performs a **case-insensitive** search and returns data directly from the local SQLite store for maximum speed.

---

## 🐳 Deployment
The project is fully containerized. Use the provided **Dockerfile** to deploy the service across any environment (Windows, Linux, MacOS).

---

## 🧪 Testing
Run automated tests to verify the LINQ grouping and summation logic:

```bash
dotnet test

# Build the image
docker build -t demographics-service .

# Run the container
docker run -p 5000:80 demographics-service

