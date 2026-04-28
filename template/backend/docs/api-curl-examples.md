# API curl Examples

Base URL: `http://localhost:8080`

All endpoints except **POST /api/auth** and **POST /api/users** require a Bearer token:
```bash
-H "Authorization: Bearer <token>"
```

---

## Auth

### Authenticate (get token)
```bash
curl -s -X POST http://localhost:8080/api/Auth \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@example.com",
    "password": "Admin@123!"
  }'
```
**Response 200**
```json
{
  "data": {
    "token": "eyJhbGci...",
    "email": "admin@example.com",
    "name": "admin",
    "role": "Admin"
  },
  "success": true,
  "message": "User authenticated successfully"
}
```

---

## Users

### Create user (public)
```bash
curl -s -X POST http://localhost:8080/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john",
    "email": "john@example.com",
    "password": "John@123!",
    "phone": "+5511999999999",
    "status": 1,
    "role": 1
  }'
```
**Response 201**
```json
{
  "data": {
    "id": "guid",
    "username": "john",
    "email": "john@example.com",
    "phone": "+5511999999999",
    "role": 1,
    "status": 1
  },
  "success": true,
  "message": "User created successfully"
}
```

**Password rules:** min 8 chars, at least one uppercase, one lowercase, one number, one special char (`! ? * . @ # $ % ^ & + =`).

**Enum values:**

| Field | Value | Int |
|-------|-------|-----|
| status | Active | 1 |
| status | Inactive | 2 |
| status | Suspended | 3 |
| role | Customer | 1 |
| role | Manager | 2 |
| role | Admin | 3 |

---

### Get user
```bash
TOKEN="eyJhbGci..."

curl -s http://localhost:8080/api/users/<id> \
  -H "Authorization: Bearer $TOKEN"
```
**Response 200**
```json
{
  "data": {
    "id": "guid",
    "username": "john",
    "email": "john@example.com",
    "phone": "+5511999999999",
    "role": 1,
    "status": 1
  },
  "success": true,
  "message": "User retrieved successfully"
}
```

---

### Delete user
```bash
curl -s -X DELETE http://localhost:8080/api/users/<id> \
  -H "Authorization: Bearer $TOKEN"
```
**Response 200**
```json
{ "success": true, "message": "User deleted successfully" }
```

---

## Products

### Create product
```bash
curl -s -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Wireless Mouse",
    "price": 49.90,
    "description": "Ergonomic wireless mouse",
    "category": "electronics",
    "image": "https://example.com/mouse.jpg",
    "ratingRate": 4.5,
    "ratingCount": 120
  }'
```
**Response 201**
```json
{
  "data": {
    "id": "guid",
    "title": "Wireless Mouse",
    "price": 49.90,
    "description": "Ergonomic wireless mouse",
    "category": "electronics",
    "image": "https://example.com/mouse.jpg",
    "rating": { "rate": 4.5, "count": 120 }
  },
  "success": true,
  "message": "Product created successfully"
}
```

**Field constraints:** `title` max 200, `description` max 2000, `category` max 100, `image` max 500, `price` > 0.

---

### Get product
```bash
curl -s http://localhost:8080/api/products/<id> \
  -H "Authorization: Bearer $TOKEN"
```

---

### Update product
```bash
curl -s -X PUT http://localhost:8080/api/products/<id> \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "title": "Wireless Mouse v2",
    "price": 59.90,
    "description": "Updated description",
    "category": "electronics",
    "image": "https://example.com/mouse-v2.jpg",
    "ratingRate": 4.7,
    "ratingCount": 200
  }'
```

---

### Delete product
```bash
curl -s -X DELETE http://localhost:8080/api/products/<id> \
  -H "Authorization: Bearer $TOKEN"
```

---

### List products (paginated)
```bash
curl -s "http://localhost:8080/api/products?_page=1&_size=10&_order=price%20desc" \
  -H "Authorization: Bearer $TOKEN"
```
**Query params:**

| Param | Default | Description |
|-------|---------|-------------|
| `_page` | 1 | Page number |
| `_size` | 10 | Items per page |
| `_order` | — | `title asc`, `price desc`, `category asc` (comma-separated for multiple) |

**Response 200**
```json
{
  "items": [ { "id": "guid", "title": "...", "price": 49.90, "category": "electronics", "rating": { "rate": 4.5, "count": 120 } } ],
  "totalCount": 1,
  "pageNumber": 1,
  "pageSize": 10
}
```

---

### Get all categories
```bash
curl -s http://localhost:8080/api/products/categories \
  -H "Authorization: Bearer $TOKEN"
```
**Response 200**
```json
{ "data": ["electronics", "clothing"], "success": true, "message": "Categories retrieved successfully" }
```

---

### List products by category
```bash
curl -s "http://localhost:8080/api/products/category/electronics?_page=1&_size=5" \
  -H "Authorization: Bearer $TOKEN"
```

---

## Carts

### Create cart
```bash
curl -s -X POST http://localhost:8080/api/carts \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "userId": "<user-guid>",
    "date": "2026-04-27T10:00:00Z",
    "branch": "Store SP-01",
    "products": [
      { "productId": "<product-guid>", "quantity": 2 },
      { "productId": "<product-guid-2>", "quantity": 5 }
    ]
  }'
```
**Response 201**
```json
{
  "data": {
    "id": "guid",
    "userId": "guid",
    "date": "2026-04-27T10:00:00Z",
    "branch": "Store SP-01",
    "isCancelled": false,
    "totalAmount": 249.50,
    "products": [
      {
        "productId": "guid",
        "quantity": 2,
        "unitPrice": 49.90,
        "discount": 0.00,
        "totalAmount": 99.80,
        "isCancelled": false
      }
    ]
  },
  "success": true,
  "message": "Cart created successfully"
}
```

**Quantity rules:** min 1, max 20 per item.

**Discount rules applied automatically by the server:**

| Quantity | Discount |
|----------|----------|
| < 4 | 0% |
| 4 – 9 | 10% |
| 10 – 20 | 20% |

---

### Get cart
```bash
curl -s http://localhost:8080/api/carts/<id> \
  -H "Authorization: Bearer $TOKEN"
```

---

### Update cart
```bash
curl -s -X PUT http://localhost:8080/api/carts/<id> \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "userId": "<user-guid>",
    "date": "2026-04-27T12:00:00Z",
    "branch": "Store SP-01",
    "products": [
      { "productId": "<product-guid>", "quantity": 10 }
    ]
  }'
```

---

### Delete cart
```bash
curl -s -X DELETE http://localhost:8080/api/carts/<id> \
  -H "Authorization: Bearer $TOKEN"
```

---

### Cancel a single cart item
```bash
curl -s -X DELETE http://localhost:8080/api/carts/<cart-id>/items/<item-id> \
  -H "Authorization: Bearer $TOKEN"
```

---

### List carts (paginated)
```bash
curl -s "http://localhost:8080/api/carts?_page=1&_size=10" \
  -H "Authorization: Bearer $TOKEN"
```

---

## Full flow example

```bash
# 1. Authenticate
TOKEN=$(curl -s -X POST http://localhost:8080/api/Auth \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"Admin@123!"}' \
  | grep -o '"token":"[^"]*' | cut -d'"' -f4)

# 2. Create a product
PRODUCT_ID=$(curl -s -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"title":"Keyboard","price":99.90,"category":"electronics","description":"Mechanical keyboard","image":""}' \
  | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)

# 3. Get my user id (replace with the id from POST /api/users)
USER_ID="<your-user-guid>"

# 4. Create a cart
curl -s -X POST http://localhost:8080/api/carts \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d "{
    \"userId\": \"$USER_ID\",
    \"date\": \"2026-04-27T10:00:00Z\",
    \"branch\": \"Store SP-01\",
    \"products\": [{ \"productId\": \"$PRODUCT_ID\", \"quantity\": 4 }]
  }"
```
