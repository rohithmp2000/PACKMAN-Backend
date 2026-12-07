# PackmanOrderApi — API Documentation

- **Base URL (Development):** `http://localhost:5050`
- **Swagger UI (Development):** `http://localhost:5050/swagger`
- **Swagger UI (Production):** `/api-docs`
- **Content-Type:** `application/json` (all `POST`, `PUT`, and `PATCH` endpoints accept JSON `[FromBody]`)

---

## Standard Response Envelope (`APIResponse<T>`)

Every endpoint returns a consistent `APIResponse<T>` wrapper:

```json
{
  "statusCode": 200,
  "isSuccess": true,
  "message": "Optional success or status message",
  "errorMessages": [],
  "result": {}
}
```

On error (`isSuccess: false`):

```json
{
  "statusCode": 400,
  "isSuccess": false,
  "message": "Error summary",
  "errorMessages": ["Detailed error message"],
  "result": null
}
```

---

## Authentication Header

All endpoints except `POST /api/Auth/login` require a JWT Bearer token in the `Authorization` header:

```http
Authorization: Bearer <token>
```

---

## 1. Auth (`/api/Auth`)

### 1.1 Login
- **Method & Path:** `POST /api/Auth/login`
- **Auth:** Public (`AllowAnonymous`)
- **Request Body (`LoginRequestDTO`):**

```json
{
  "username": "admin",
  "password": "admin123"
}
```

- **Success Response (`200 OK`):**

```json
{
  "statusCode": 200,
  "isSuccess": true,
  "message": "Login successful.",
  "errorMessages": [],
  "result": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": 1,
      "username": "admin",
      "fullName": "Store Administrator",
      "role": "Admin"
    }
  }
}
```

### 1.2 Current User
- **Method & Path:** `GET /api/Auth/me`
- **Auth:** Bearer Token
- **Success Response (`200 OK`):**

```json
{
  "statusCode": 200,
  "isSuccess": true,
  "message": null,
  "errorMessages": [],
  "result": {
    "id": 1,
    "username": "admin",
    "fullName": "Store Administrator",
    "role": "Admin"
  }
}
```

---

## 2. Categories (`/api/Categories`)

### 2.1 Get All Categories
- **Method & Path:** `GET /api/Categories?activeOnly=false`
- **Query Params:** `activeOnly` (optional `bool`, default `false`)
- **Success Response (`200 OK`):**

```json
{
  "statusCode": 200,
  "isSuccess": true,
  "message": null,
  "errorMessages": [],
  "result": [
    {
      "id": 1,
      "name": "Beverages",
      "description": "Hot & cold refreshing drinks",
      "imageUrl": "/uploads/categories/beverages.svg",
      "isActive": true,
      "productCount": 2,
      "createdAt": "2026-12-05T06:00:00Z",
      "updatedAt": "2026-12-05T06:00:00Z"
    }
  ]
}
```

### 2.2 Get Category by ID
- **Method & Path:** `GET /api/Categories/{id}`
- **Example:** `GET /api/Categories/1`

### 2.3 Create Category
- **Method & Path:** `POST /api/Categories`
- **Request Body (`CategoryRequestDTO`):**
  - `imageBase64` accepts either a raw base64 string or a data URI (`data:image/png;base64,...`). Optional.

```json
{
  "name": "Desserts",
  "description": "Cakes, tarts, and sweet treats",
  "isActive": true,
  "removeImage": false,
  "imageBase64": "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAA...",
  "imageFileName": "desserts.png"
}
```

- **Success Response (`201 Created`):**

```json
{
  "statusCode": 201,
  "isSuccess": true,
  "message": "Category created successfully.",
  "errorMessages": [],
  "result": {
    "id": 5,
    "name": "Desserts",
    "description": "Cakes, tarts, and sweet treats",
    "imageUrl": "/uploads/categories/a1b2c3d4.png",
    "isActive": true,
    "productCount": 0,
    "createdAt": "2026-12-05T06:30:00Z",
    "updatedAt": "2026-12-05T06:30:00Z"
  }
}
```

### 2.4 Full Update Category (`PUT`)
- **Method & Path:** `PUT /api/Categories/{id}`
- **Request Body (`CategoryRequestDTO`):** replaces all editable fields (`name` is required).

```json
{
  "name": "Bakery & Desserts",
  "description": "Freshly baked pastries and cakes",
  "isActive": true,
  "removeImage": false,
  "imageBase64": null,
  "imageFileName": null
}
```

### 2.5 Partial Update Category (`PATCH`)
- **Method & Path:** `PATCH /api/Categories/{id}`
- **Request Body (`CategoryPatchRequestDTO`):** only include fields you want to change; omitted/`null` fields retain their existing values.

```json
{
  "isActive": false
}
```

### 2.6 Delete Category
- **Method & Path:** `DELETE /api/Categories/{id}`
- **Note:** Fails with `400 Bad Request` if the category still has linked products.

---

## 3. Products (`/api/Products`)

### 3.1 Get All Products
- **Method & Path:** `GET /api/Products?categoryId=1&search=latte&activeOnly=true`
- **Query Params (all optional):** `categoryId` (`int`), `search` (`string`), `activeOnly` (`bool`)
- **Success Response (`200 OK`):**

```json
{
  "statusCode": 200,
  "isSuccess": true,
  "message": null,
  "errorMessages": [],
  "result": [
    {
      "id": 1,
      "name": "Iced Latte",
      "description": "Double espresso over chilled milk and ice",
      "price": 4.5,
      "categoryId": 1,
      "categoryName": "Beverages",
      "imageUrl": "/uploads/products/iced-latte.svg",
      "isActive": true,
      "createdAt": "2026-12-05T06:00:00Z",
      "updatedAt": "2026-12-05T06:00:00Z"
    }
  ]
}
```

### 3.2 Get Product by ID
- **Method & Path:** `GET /api/Products/{id}`

### 3.3 Create Product
- **Method & Path:** `POST /api/Products`
- **Request Body (`ProductRequestDTO`):**

```json
{
  "name": "Caramel Macchiato",
  "description": "Espresso with steamed milk and caramel drizzle",
  "price": 5.25,
  "categoryId": 1,
  "isActive": true,
  "removeImage": false,
  "imageBase64": "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAA...",
  "imageFileName": "macchiato.png"
}
```

### 3.4 Full Update Product (`PUT`)
- **Method & Path:** `PUT /api/Products/{id}`
- **Request Body (`ProductRequestDTO`):**

```json
{
  "name": "Caramel Macchiato",
  "description": "Updated description",
  "price": 5.50,
  "categoryId": 1,
  "isActive": true,
  "removeImage": false,
  "imageBase64": null,
  "imageFileName": null
}
```

### 3.5 Partial Update Product (`PATCH`)
- **Method & Path:** `PATCH /api/Products/{id}`
- **Request Body (`ProductPatchRequestDTO`):** only send the fields to update (e.g., price only):

```json
{
  "price": 4.95
}
```

### 3.6 Delete Product
- **Method & Path:** `DELETE /api/Products/{id}`
- **Note:** Fails with `400 Bad Request` if the product is referenced by existing order items.

---

## 4. Orders (`/api/Orders`)

### 4.1 Get All Orders
- **Method & Path:** `GET /api/Orders`

### 4.2 Get Order by ID
- **Method & Path:** `GET /api/Orders/{id}`

### 4.3 Create / Save Order
- **Method & Path:** `POST /api/Orders`
- **Request Body (`CreateOrderRequestDTO`):**

```json
{
  "items": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 3,
      "quantity": 1
    }
  ]
}
```

- **Success Response (`201 Created`):**

```json
{
  "statusCode": 201,
  "isSuccess": true,
  "message": "Order saved successfully.",
  "errorMessages": [],
  "result": {
    "id": 1,
    "orderNumber": "ORD-20261205-0001",
    "orderDateTime": "2026-12-05T06:45:00Z",
    "subtotal": 12.25,
    "grandTotal": 12.25,
    "createdByUsername": "admin",
    "items": [
      {
        "id": 1,
        "productId": 1,
        "productName": "Iced Latte",
        "unitPrice": 4.5,
        "quantity": 2,
        "lineTotal": 9.0
      },
      {
        "id": 2,
        "productId": 3,
        "productName": "Butter Croissant",
        "unitPrice": 3.25,
        "quantity": 1,
        "lineTotal": 3.25
      }
    ]
  }
}
```
