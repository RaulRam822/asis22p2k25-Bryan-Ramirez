USE `bdasis22p2k25` ;
CREATE TABLE IF NOT EXISTS `bdasis22p2k25`.`tbl_bodegas` (
  `codigo_bodega` VARCHAR(5) NOT NULL,
  `nombre_bodega` VARCHAR(60) NULL,
  `estatus_bodega` VARCHAR(1) NULL,
  PRIMARY KEY (`codigo_bodega`))