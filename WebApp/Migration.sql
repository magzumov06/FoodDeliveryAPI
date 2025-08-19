
CREATE TABLES PRODUCTS_DB; 

CREATE TABLE Categories (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(50) NOT NULL,
    UpdateDate DATE,
    CreateDate DATE
);


CREATE TABLE Products (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    Price DECIMAL(18,2) NOT NULL,
    CategoryId INT REFERENCES Categories(Id) ON DELETE SET NULL,
    IsAvailable BOOLEAN NOT NULL DEFAULT true,
    UpdateDate DATE,
    CreateDate DATE
);

CREATE TABLE Couriers (
    Id SERIAL PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50),
    Phone VARCHAR(20),
    IsAvailable BOOLEAN NOT NULL DEFAULT true,
    UpdateDate DATE,
    CreateDate DATE
);


CREATE TABLE Statuses (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(50) NOT NULL,
    UpdateDate DATE,
    CreateDate DATE
);


CREATE TABLE Orders (
    Id SERIAL PRIMARY KEY,
    OrderDate TIMESTAMP NOT NULL DEFAULT NOW(),
    TotalAmount DECIMAL(18,2) NOT NULL,
    StatusId INT NOT NULL REFERENCES Statuses(Id),
    CourierId INT REFERENCES Couriers(Id),
    UpdateDate DATE,
    CreateDate DATE
);


CREATE TABLE OrderItems (
    Id SERIAL PRIMARY KEY,
    OrderId INT NOT NULL REFERENCES Orders(Id) ON DELETE CASCADE,
    ProductId INT NOT NULL REFERENCES Products(Id),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(18,2) NOT NULL,
    UpdateDate DATE,
    CreateDate DATE
);