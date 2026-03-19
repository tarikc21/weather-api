# 🌦️ Weather API (C#)

Simple ASP.NET Core Web API that fetches real-time weather data from OpenWeather API.

---

## 🚀 Features

* Get current weather by city
* Uses HttpClient
* Clean architecture (Controllers, Services, DTOs)
* Async/await support

---

## 📡 Endpoint

GET /api/weather/{city}

### Example:

```
/api/weather/sarajevo
```

---

## 🧪 Example Response

```json
{
  "city": "Sarajevo",
  "temperature": 8.95,
  "description": "broken clouds"
}
```

---

## ⚙️ Technologies

* ASP.NET Core
* C#
* OpenWeather API

---

## 📌 Notes

* API key is required (not included in repo)
* You can get a free API key from https://openweathermap.org/
