
from fastapi import FastAPI, HTTPException

app = FastAPI(
    title="Product Management API",
    version="1.0.0"
)

products = [
    {"id": 1, "name": "Laptop", "price": 45000, "stock": 10},
    {"id": 2, "name": "Mouse", "price": 500, "stock": 25},
    {"id": 3, "name": "Keyboard", "price": 1200, "stock": 15},
    {"id": 4, "name": "Headphones", "price": 1500, "stock": 0},
    {"id": 5, "name": "Monitor", "price": 12000, "stock": 8}
]


@app.get("/")
def home():
    return {"message": "Product Management API is running"}


@app.get("/products")
def get_products():
    return products


@app.get("/products/search")
def search_products(name: str):
    return [
        product for product in products
        if name.lower() in product["name"].lower()
    ]


@app.get("/products/{product_id}")
def get_product(product_id: int):
    for product in products:
        if product["id"] == product_id:
            return product

    raise HTTPException(
        status_code=404,
        detail="Product not found"
    )


@app.get("/products/{product_id}/availability")
def check_availability(product_id: int):
    product = get_product(product_id)

    return {
        "product": product["name"],
        "stock": product["stock"],
        "available": product["stock"] > 0
    }
