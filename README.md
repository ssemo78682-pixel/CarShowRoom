# Car Showroom
<img width="1370" height="772" alt="ec9a11d4-237f-428e-8b31-07f053e50449" src="https://github.com/user-attachments/assets/29622f1b-7edf-4e36-89c4-41c566bf98e0" />


A Windows desktop application for a car showroom, built in C# with Windows Forms.
Customers browse the cars on display and save the ones they like; the owner
manages the car list.

Built as a university team project.

## Features

Customer

- Log in with a name and phone number
- Browse every car in a table: brand, model, year, colour and price
- Select a car to see its photo and details
- Like a car, and switch to a view that shows only the liked cars

Owner

- Log in with the owner pass key
- Add a car with a unique ID, with a check for duplicate IDs
- Search, edit and remove cars
- Step through the cars one at a time
- Every change is written back to `cars.txt`

## Built with

- C# / .NET Framework 4.7.2
- Windows Forms (WinForms)
- Data stored in plain text files: `cars.txt`, `users.txt`, `favorites.txt`

## Getting started

1. Windows with Visual Studio 2019 or newer, .NET desktop workload installed.
2. Open `Project File Processing.sln`.
3. Build and run with F5.
4. Keep `cars.txt` and `users.txt` next to the executable. `favorites.txt` is
   created the first time a car is liked.

## Demo accounts

- Customer: name `sama`, phone `0210`
- Owner: pass key `123456789`

## My contribution

- Owned the visual design of the application
- Built the login form end to end, for both the customer and the owner
- Worked out the idea and the flow of the screens together with a teammate
- Built the remaining forms together with the rest of the team

## Notes

- The cars, accounts and images are sample data, for demonstration only.
- Passwords and the owner key are stored in plain text because this is a
  coursework project. A production version would hash them and use a real
  database.
