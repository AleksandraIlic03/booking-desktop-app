# Booking Desktop App

A Windows desktop application for booking accommodation and guided tours, with a separate
interface for each type of user.

## Features

- **Guest**: search and book accommodation, request date changes, leave reviews, use forums
- **Owner**: register accommodation, rate guests, handle requests, view statistics and
  suggestions, take part in forums
- **Guide**: create and run tours, follow them live, handle tour requests, view reviews
  and statistics
- **Tourist**: search and reserve tours, track them, rate them, request custom tours
- **Extras**: PDF reports, charts, notifications and two languages

## Tech stack

C#, .NET 8, WPF (XAML), MVVM, MahApps.Metro, LiveCharts, OxyPlot, QuestPDF.
Data is stored in CSV files.

## Running locally

Requires Windows and the .NET 8 SDK:

```
dotnet run --project BookingApp.csproj
```

## About

Team project for a university course at the Faculty of Technical Sciences,
University of Novi Sad.
