# User stories: Product catalog

# User Story - US-101

## Story ID
* US-101

## Story Title
* List and add products

## Story Points
* 5

## Description
* As a shopper, I want to see the products and staff to add one, so that the shop has things to buy.

## Acceptance Criteria
* AC-1: Given products exist, When I call GET /api/products, Then they are returned as a JSON list with id, name, sku, price and stock.
* AC-2: Given I send a name, a sku and a price, When I call POST /api/products, Then the product is saved and returned with its id and the status 201.
* AC-3: Given I send a product with no name or a negative price, When I call POST /api/products, Then nothing is saved and the status is 400 with a message.
* AC-4: Given the Products page is open, When it loads, Then it lists the products from the API, and says so when there are none.

## Edge Cases
* A sku another product already has is refused with 409.

## Traceability
### Parent Epic
* EP-101

### Requirement Tags
* N/A

### Dependencies
* N/A

## Visual Design Context
- **Screen ID(s)**: N/A

## Stories

| Story ID | Title | Points | Ready |
|---|---|---|---|
| US-101 | List and add products | 5 | Yes |

## Delivery order

1. US-101
