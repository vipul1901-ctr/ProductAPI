--  Total stock value per category
SELECT Category, SUM(Price * Stock) AS TotalValue
FROM Products
GROUP BY Category
ORDER BY TotalValue DESC;

-- Top 2 most expensive products in each category
WITH CTE AS (
    SELECT *, ROW_NUMBER() OVER (PARTITION BY Category ORDER BY Price DESC) AS rn
    FROM Products
)
SELECT Id, Name, Category, Price, Stock
FROM CTE
WHERE rn <= 2;