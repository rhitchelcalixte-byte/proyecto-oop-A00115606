
-- ==========================================
-- PROYECTO: SISTEMA DE GESTION DE RESTAURANTE
-- PROGRAMADO POR: RITHCHEL CALIXTEs
-- BASE DE DATOS: POSTGRESQL
-- ==========================================

-- TABLA 1: CATEGORIAS
CREATE TABLE categorias (
    id_categoria SERIAL PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL UNIQUE,
    descripcion VARCHAR(150)
);

-- TABLA 2: PLATOS
CREATE TABLE platos (
    id_plato SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    precio NUMERIC(10,2) NOT NULL CHECK (precio > 0),
    disponibilidad BOOLEAN NOT NULL DEFAULT TRUE,
    id_categoria INT NOT NULL,
    FOREIGN KEY (id_categoria)
        REFERENCES categorias(id_categoria)
);

-- TABLA 3: MESAS
CREATE TABLE mesas (
    id_mesa SERIAL PRIMARY KEY,
    numero INT NOT NULL UNIQUE,
    capacidad INT NOT NULL CHECK (capacidad > 0),
    estado VARCHAR(20) NOT NULL
        CHECK (estado IN ('Disponible', 'Ocupada', 'Reservada'))
);

-- TABLA 4: PEDIDOS
CREATE TABLE pedidos (
    id_pedido SERIAL PRIMARY KEY,
    id_mesa INT NOT NULL,
    fecha TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    estado VARCHAR(20) NOT NULL
        CHECK (estado IN ('Pendiente', 'Preparando', 'Entregado', 'Cancelado')),
    FOREIGN KEY (id_mesa)
        REFERENCES mesas(id_mesa)
);

-- TABLA 5: DETALLE DE PEDIDOS
CREATE TABLE detalle_pedido (
    id_detalle SERIAL PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_plato INT NOT NULL,
    cantidad INT NOT NULL CHECK (cantidad > 0),
    precio_unitario NUMERIC(10,2) NOT NULL CHECK (precio_unitario > 0),
    FOREIGN KEY (id_pedido)
        REFERENCES pedidos(id_pedido),
    FOREIGN KEY (id_plato)
        REFERENCES platos(id_plato),
    UNIQUE (id_pedido, id_plato)
);


-- ==========================================
-- INSERTAR CATEGORIAS
-- ==========================================

INSERT INTO categorias (nombre, descripcion) VALUES
('Entradas', 'Platos para comenzar'),
('Carnes', 'Platos preparados con carnes'),
('Pastas', 'Diferentes tipos de pastas'),
('Pescados', 'Platos de pescados y mariscos'),
('Ensaladas', 'Ensaladas frescas'),
('Bebidas', 'Bebidas frias y calientes'),
('Postres', 'Dulces y postres'),
('Especiales', 'Platos especiales de la casa');

-- ==========================================
-- INSERTAR PLATOS
-- ==========================================

INSERT INTO platos (nombre, precio, disponibilidad, id_categoria) VALUES
('Papas fritas', 150, TRUE, 1),
('Pollo a la plancha', 350, TRUE, 2),
('Espaguetis', 280, TRUE, 3),
('Pescado frito', 450, TRUE, 4),
('Ensalada Cesar', 220, TRUE, 5),
('Jugo natural', 100, TRUE, 6),
('Flan de leche', 130, TRUE, 7),
('Filete especial', 550, TRUE, 8),
('Hamburguesa', 300, TRUE, 2),
('Limonada', 120, TRUE, 6);

-- ==========================================
-- INSERTAR MESAS
-- ==========================================

INSERT INTO mesas (numero, capacidad, estado) VALUES
(1, 2, 'Disponible'),
(2, 4, 'Ocupada'),
(3, 4, 'Disponible'),
(4, 6, 'Reservada'),
(5, 2, 'Ocupada'),
(6, 8, 'Disponible'),
(7, 4, 'Reservada'),
(8, 6, 'Disponible');

-- ==========================================
-- INSERTAR PEDIDOS
-- ==========================================

INSERT INTO pedidos (id_mesa, estado) VALUES
(1, 'Pendiente'),
(2, 'Preparando'),
(3, 'Entregado'),
(4, 'Pendiente'),
(5, 'Entregado'),
(6, 'Preparando'),
(7, 'Pendiente'),
(8, 'Entregado');

-- ==========================================
-- INSERTAR DETALLES DE PEDIDOS
-- ==========================================

INSERT INTO detalle_pedido
(id_pedido, id_plato, cantidad, precio_unitario) VALUES
(1, 1, 2, 150),
(1, 6, 2, 100),
(2, 2, 1, 350),
(2, 3, 2, 280),
(3, 4, 1, 450),
(4, 5, 2, 220),
(5, 7, 2, 130),
(6, 8, 1, 550),
(7, 9, 2, 300),
(8, 10, 3, 120),
(3, 6, 1, 100),
(5, 1, 1, 150);



-- 1. Mostrar todos los platos
SELECT * FROM platos;

-- 2. Buscar platos con precio mayor a 250
SELECT * FROM platos
WHERE precio > 250;

-- 3. Ordenar platos por precio
SELECT * FROM platos
ORDER BY precio DESC;

-- 4. Contar platos por categoria
SELECT id_categoria, COUNT(*) AS total_platos
FROM platos
GROUP BY id_categoria;

-- 5. Categorias con mas de un plato
SELECT id_categoria, COUNT(*) AS total_platos
FROM platos
GROUP BY id_categoria
HAVING COUNT(*) > 1;

-- 6. INNER JOIN: platos y categorias
SELECT p.nombre AS plato,
       c.nombre AS categoria,
       p.precio
FROM platos p
INNER JOIN categorias c
ON p.id_categoria = c.id_categoria;

-- 7. LEFT JOIN: mostrar todas las categorias
SELECT c.nombre AS categoria,
       p.nombre AS plato
FROM categorias c
LEFT JOIN platos p
ON c.id_categoria = p.id_categoria;

-- 8. Mostrar pedidos con sus mesas
SELECT pe.id_pedido,
       m.numero AS numero_mesa,
       pe.estado,
       pe.fecha
FROM pedidos pe
INNER JOIN mesas m
ON pe.id_mesa = m.id_mesa;

-- 9. Subconsulta: platos con precio superior al promedio
SELECT nombre, precio
FROM platos
WHERE precio > (
    SELECT AVG(precio)
    FROM platos
);

-- 10. Calcular el total vendido por pedido
SELECT dp.id_pedido,
       SUM(dp.cantidad * dp.precio_unitario) AS total_pedido
FROM detalle_pedido dp
GROUP BY dp.id_pedido
ORDER BY total_pedido DESC;
