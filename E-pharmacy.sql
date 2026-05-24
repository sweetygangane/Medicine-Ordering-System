

-- =========================================
-- USERS TABLE
-- =========================================
CREATE TABLE USERS
(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    FIRSTNAME VARCHAR(100),
    LASTNAME VARCHAR(100),
    PASSWORD VARCHAR(100),
    EMAIL VARCHAR(100),
    FUND DECIMAL(18,2),
    TYPE VARCHAR(100),
    STATUS VARCHAR(50),
    CREATEDON DATETIME DEFAULT GETDATE()
);
GO

-- =========================================
-- MEDICINE TABLE
-- =========================================
CREATE TABLE MEDICINE
(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    NAME VARCHAR(100),
    MANUFACTURER VARCHAR(100),
    UNITPRICE DECIMAL(18,2),
    DISCOUNT DECIMAL(18,2),
    QUANTITY INT,
    EXPDATE DATETIME,
    IMAGEURL VARCHAR(200),
    STATUS VARCHAR(50),
    TYPE VARCHAR(50)
);
GO

-- =========================================
-- CART TABLE
-- =========================================
CREATE TABLE CART
(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    USERID INT,
    MEDICINEID INT,
    UNITPRICE DECIMAL(18,2),
    DISCOUNT DECIMAL(18,2),
    QUANTITY INT,
    TOTALPRICE DECIMAL(18,2)
);
GO

-- =========================================
-- ORDERS TABLE
-- =========================================
CREATE TABLE ORDERS
(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    USERID INT,
    ORDERNO VARCHAR(100),
    ORDERTOTAL DECIMAL(18,2),
    ORDERSTATUS VARCHAR(100)
);
GO

-- =========================================
-- ORDERITEMS TABLE
-- =========================================
CREATE TABLE ORDERITEMS
(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    ORDERID INT,
    MEDICINEID INT,
    UNITPRICE DECIMAL(18,2),
    DISCOUNT DECIMAL(18,2),
    QUANTITY INT,
    TOTALPRICE DECIMAL(18,2)
);
GO

-- =========================================
-- SP REGISTER
-- =========================================
CREATE PROCEDURE sp_register
(
    @FirstName VARCHAR(100),
    @LastName VARCHAR(100),
    @Password VARCHAR(100),
    @Email VARCHAR(100),
    @Fund DECIMAL(18,2),
    @Type VARCHAR(100),
    @Status VARCHAR(50)
)
AS
BEGIN

    INSERT INTO USERS
    (
        FIRSTNAME,
        LASTNAME,
        PASSWORD,
        EMAIL,
        FUND,
        TYPE,
        STATUS
    )
    VALUES
    (
        @FirstName,
        @LastName,
        @Password,
        @Email,
        @Fund,
        @Type,
        @Status
    )

END
GO

-- =========================================
-- SP LOGIN
-- =========================================
CREATE PROCEDURE sp_login
(
    @Email VARCHAR(100),
    @Password VARCHAR(100)
)
AS
BEGIN

    SELECT *
    FROM USERS
    WHERE EMAIL = @Email
    AND PASSWORD = @Password

END
GO

-- =========================================
-- SP VIEW USER
-- =========================================
CREATE PROCEDURE sp_viewUser
(
    @ID INT
)
AS
BEGIN

    SELECT *
    FROM USERS
    WHERE ID = @ID

END
GO

-- =========================================
-- SP UPDATE PROFILE
-- =========================================
CREATE PROCEDURE sp_updateProfile
(
    @FirstName VARCHAR(100),
    @LastName VARCHAR(100),
    @Password VARCHAR(100),
    @Email VARCHAR(100)
)
AS
BEGIN

    UPDATE USERS
    SET
        FIRSTNAME = @FirstName,
        LASTNAME = @LastName,
        PASSWORD = @Password
    WHERE EMAIL = @Email

END
GO

-- =========================================
-- SP ADD TO CART
-- =========================================
CREATE PROCEDURE sp_AddToCart
(
    @UserId INT,
    @MedicineId INT,
    @UnitPrice DECIMAL(18,2),
    @Discount DECIMAL(18,2),
    @Quantity INT,
    @TotalPrice DECIMAL(18,2)
)
AS
BEGIN

    INSERT INTO CART
    (
        USERID,
        MEDICINEID,
        UNITPRICE,
        DISCOUNT,
        QUANTITY,
        TOTALPRICE
    )
    VALUES
    (
        @UserId,
        @MedicineId,
        @UnitPrice,
        @Discount,
        @Quantity,
        @TotalPrice
    )

END
GO

-- =========================================
-- SP PLACE ORDER
-- =========================================
CREATE PROCEDURE sp_placeOrder
(
    @ID INT
)
AS
BEGIN

    DECLARE @OrderNo VARCHAR(100)

    SET @OrderNo =
        'ORD' + CAST(
            DATEPART(MILLISECOND, GETDATE())
            AS VARCHAR(20))

    INSERT INTO ORDERS
    (
        USERID,
        ORDERNO,
        ORDERTOTAL,
        ORDERSTATUS
    )
    SELECT
        USERID,
        @OrderNo,
        SUM(TOTALPRICE),
        'Pending'
    FROM CART
    WHERE USERID = @ID
    GROUP BY USERID

END
GO

-- =========================================
-- SP ORDER LIST
-- =========================================
CREATE PROCEDURE sp_OrderList
(
    @Type VARCHAR(100),
    @ID INT
)
AS
BEGIN

    IF(@Type = 'Admin')
    BEGIN

        SELECT *
        FROM ORDERS

    END

    ELSE
    BEGIN

        SELECT *
        FROM ORDERS
        WHERE USERID = @ID

    END

END
GO

-- =========================================
-- SP ADD UPDATE MEDICINE
-- =========================================
CREATE PROCEDURE sp_addUpdateMedicine
(
    @Name VARCHAR(100),
    @Manufacturer VARCHAR(100),
    @UnitPrice DECIMAL(18,2),
    @Discount DECIMAL(18,2),
    @Quantity INT,
    @EXPDATE DATETIME,
    @IMAGEURL VARCHAR(200),
    @STATUS VARCHAR(50),
    @Type VARCHAR(50)
)
AS
BEGIN

    INSERT INTO MEDICINE
    (
        NAME,
        MANUFACTURER,
        UNITPRICE,
        DISCOUNT,
        QUANTITY,
        EXPDATE,
        IMAGEURL,
        STATUS,
        TYPE
    )
    VALUES
    (
        @Name,
        @Manufacturer,
        @UnitPrice,
        @Discount,
        @Quantity,
        @EXPDATE,
        @IMAGEURL,
        @STATUS,
        @Type
    )

END
GO

-- =========================================
-- SP USER LIST
-- =========================================
CREATE PROCEDURE sp_userList
AS
BEGIN

    SELECT *
    FROM USERS

END
GO

-- =========================================
-- TEST DATA
-- =========================================
INSERT INTO USERS
(
    FIRSTNAME,
    LASTNAME,
    PASSWORD,
    EMAIL,
    FUND,
    TYPE,
    STATUS
)
VALUES
(
    'Admin',
    'User',
    '123',
    'admin@gmail.com',
    0,
    'Admin',
    'Active'
);
GO

-- =========================================
-- CHECK DATA
-- =========================================
SELECT * FROM USERS;
SELECT * FROM MEDICINE;
SELECT * FROM CART;
SELECT * FROM ORDERS;
SELECT * FROM ORDERITEMS;
GO
