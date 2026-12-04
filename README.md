# Hannah Kat's Vinyl Collective

**Online and In-Person Vinyl Store**

---

## See the wireframe here https://github.com/hannahkb0613/hannahkat-vinyl-ui-wireframe

---

## About

*Note: Hannah Kat's Vinyl Collective is a fictional business created for a web development project; the details below are made up to give the site a realistic context.*

Welcome to Hannah Kat's Vinyl Collective, a multi-service music destination for all things vinyl! We believe that music is a universal language that will always bring people together no matter what. Our passion for music fuels everything we do, and we want to share the sounds we have found with the world. Our shop takes pride in curating unique selections that cater to everyone's taste, ensuring that you find something special every time you visit our online or in-person store.

Our extensive vinyl collection features a vast and diverse range of genres like hip-hop to jazz and features records from eras containing the oldies but goodies all the way to today's top hits. In times like these, a little connection goes a long way and we hope to bridge even more gaps with our sounds! Located in the heart of the NYC music district, whether audiophiles or just embarking on building a record collection, our store is here to serve in finding you the perfect sounds to complement your lifestyle. All are welcome to relax, browse, and shop!

---

## About This Version

This is an **ASP.NET Core MVC prototype** of the Vinyl Collective e-store. The original site was built with PHP and MySQL. This version rebuilds the core of the store using the Model-View-Controller pattern and Entity Framework Core, following the structure taught in class.

---

## Screenshots

![Home](Screenshots/image01.png)
![Catalog](Screenshots/image02.png)
![Cart](Screenshots/image04.png)
![Manage Albums](Screenshots/image03.png)

---

## Site Features

- Product catalog loaded from a SQL Server database with Entity Framework Core
- Browse by category (albums, second-hand, antique, signed, exclusive)
- Home page with a "New Arrivals" section showing the 3 newest albums
- Shopping cart stored in session state (add, remove, clear, and see the total)
- Manage Albums page for staff to add and delete albums
- Form validation on the Add Album page
- Confirmation messages after adding or deleting items (TempData)
- Responsive layout with Bootstrap, styled to match the original site

---

## MVC Structure

| Part | Files | What it does |
|------|-------|--------------|
| **Models** | `Album.cs`, `Category.cs` | Database entities. One category has many albums. |
| **View Models** | `CatalogViewModel.cs`, `AlbumViewModel.cs` | Pass lists and form data from controllers to views |
| **Cart** | `Cart.cs`, `CartItem.cs` | Saves cart items in session as JSON |
| **Data Layer** | `Models/DataLayer/VinylContext.cs`, `AlbumConfig.cs` | EF Core context, relationships, and seed data |
| **Controllers** | `HomeController`, `CatalogController`, `AlbumController`, `CartController` | Get data from the database and choose which view to show |
| **Views** | `Views/Home`, `Views/Catalog`, `Views/Album`, `Views/Cart`, `Views/Shared/_Layout.cshtml` | Razor pages that display the data |

---

## Coming Soon

- Checkout and saving orders to the database
- Customer login and registration
- Search by title or artist
- Manage categories page
- Vinyl Accessories, Repair, and Care product pages

---

## 👩‍💻 Author

**Hannah Bauer** – Frontend Development & UX Design

Check out more of my work: [GitHub Profile](https://github.com/hannahkb0613)
