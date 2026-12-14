# wkd_adventure

The wkd_adventure project is a web application built using ASP.NET Core MVC framework. It provides functionality for managing bookings and administrators within the application.

## Prerequisites
To run and debug this you need the following 
- Visual Studio 2026

This should allow you to run and debug the application. 

(the website was built using Visual Studio 2026, but it should work with any version of Visual Studio that supports ASP.NET Core MVC)


## Features
- User Entry: Allows users to enter their details and book adventures.
- Data Validation: Ensures that user inputs are validated before processing.
- Admin Area: Provides an admin area for managing bookings, adventure types, and administrators.
	- Manage Bookings: Admins can manage user bookings.


## Todo
- Capture user details : We could use Entra ID and Google to capture user details and prefill the form with their information.
- Capture special requirements : Need to add a field to capture any special requirements (health and safety) or requests from the user.
- Secure Admin Area : We need to secure the admin area and only allow authorized users to access it. (and hide the admin area from the public). 


### Getting Started
- Clone the repository:

- Open the project in Visual Studio. 
- Build/Run in https mode. 
- On first run 
  - The database migration function is called in program.cs and should create all the tables in local SQL Server. 
  - The Admins and AdventureTypes tables are seeded with initial data. (see Models/SeedData.cs & Models/SeedAdmins.cs)
	 

## User Guide

The HomePage has a top bar with menu items. In the main page the user has options to see the adventure types available and sign in to make a booking.
![image](images/wkd_homepage.jpg)


| Action | Description | Image|
|---|---|----|
| Make a Booking (top menu) | opens a mock sign-in form |![image](images/wkd_social_signin.jpg)|
| Select Adventure Type | Once signed in , User is directed to pick an adventure type |![image](images/make_booking1.jpg)|
| Enter Details | User enters their details and clicks Create |![image](images/make_booking2.jpg)|


Note : In the prototype , the admin area is not secured and is visible to all users. 

## Admins Guide


|Action | Description | Image|
|---|---|----|
|Manage Bookings | Admin can manage user bookings |![image](images/Admin-ManageBookings.jpg)|

