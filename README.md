# Checkout Kata

This solution implements the Checkout Kata using a clear, test-driven development (TDD) approach.  
The purpose is to build a checkout system that supports:

- Scanning items in any order  
- Unit pricing for each SKU  
- Special multi-buy pricing  
- Validation for unknown SKUs  


---

## TDD Approach

The entire project was built using strict TDD, following the Red → Green → Refactor cycle:

1. **Red:** Write a failing test that describes the next behaviour  
2. **Green:** Implement the smallest amount of code needed to make the test pass  
3. **Refactor:** Clean up the design while keeping all tests passing  

My commit history reflects this process clearly, starting with empty checkout behaviour and gradually introducing unit pricing, special pricing, validation, and final cleanup.

---

## Pricing Rules Used

| SKU | Unit Price | Special Offer |
|-----|------------|----------------|
| A   | 50         | 3 for 130     |
| B   | 30         | 2 for 45      |
| C   | 20         | None          |
| D   | 15         | None          |

---

## ▶️ How to Run Tests

From the project root:

```bash
dotnet test
