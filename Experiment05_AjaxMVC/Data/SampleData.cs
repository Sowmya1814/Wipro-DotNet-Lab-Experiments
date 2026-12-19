using Experiment05_AjaxMVC.Models;

namespace Experiment05_AjaxMVC.Data
{
    public static class SampleData
    {
        public static List<Country> Countries = new()
        {
            new() { CountryId = 1, Name = "India" },
            new() { CountryId = 2, Name = "USA" },
            new() { CountryId = 3, Name = "Australia" }
        };

        public static List<State> States = new()
        {
            new() { StateId = 1, Name = "Tamil Nadu", CountryId = 1 },
            new() { StateId = 2, Name = "Karnataka", CountryId = 1 },
            new() { StateId = 3, Name = "Kerala", CountryId = 1 },

            new() { StateId = 4, Name = "California", CountryId = 2 },
            new() { StateId = 5, Name = "Texas", CountryId = 2 },

            new() { StateId = 6, Name = "Victoria", CountryId = 3 },
            new() { StateId = 7, Name = "New South Wales", CountryId = 3 }
        };

        public static List<City> Cities = new()
        {
            new() { CityId = 1, Name = "Chennai", StateId = 1 },
            new() { CityId = 2, Name = "Coimbatore", StateId = 1 },
            new() { CityId = 3, Name = "Hosur", StateId = 1 },

            new() { CityId = 4, Name = "Bengaluru", StateId = 2 },
            new() { CityId = 5, Name = "Mysuru", StateId = 2 },

            new() { CityId = 6, Name = "Kochi", StateId = 3 },
            new() { CityId = 7, Name = "Thiruvananthapuram", StateId = 3 },

            new() { CityId = 8, Name = "Los Angeles", StateId = 4 },
            new() { CityId = 9, Name = "San Francisco", StateId = 4 },

            new() { CityId = 10, Name = "Dallas", StateId = 5 },
            new() { CityId = 11, Name = "Houston", StateId = 5 },

            new() { CityId = 12, Name = "Melbourne", StateId = 6 },
            new() { CityId = 13, Name = "Geelong", StateId = 6 },

            new() { CityId = 14, Name = "Sydney", StateId = 7 },
            new() { CityId = 15, Name = "Newcastle", StateId = 7 }
        };

        public static List<Product> Products = new()
        {
            new() { ProductId = 1, Name = "Laptop", Category = "Electronics", Price = 45000 },
            new() { ProductId = 2, Name = "Wireless Mouse", Category = "Accessories", Price = 500 },
            new() { ProductId = 3, Name = "Keyboard", Category = "Accessories", Price = 1200 },
            new() { ProductId = 4, Name = "Headphones", Category = "Electronics", Price = 1500 },
            new() { ProductId = 5, Name = "Smartphone", Category = "Electronics", Price = 25000 },
            new() { ProductId = 6, Name = "Laptop Bag", Category = "Accessories", Price = 900 },
            new() { ProductId = 7, Name = "Monitor", Category = "Electronics", Price = 12000 },
            new() { ProductId = 8, Name = "USB Cable", Category = "Accessories", Price = 300 },
            new() { ProductId = 9, Name = "Notebook", Category = "Stationery", Price = 100 },
            new() { ProductId = 10, Name = "Pen", Category = "Stationery", Price = 20 }
        };
    }
}