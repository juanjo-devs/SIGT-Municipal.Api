# Helper para resetear la base de datos (DROP + CREATE)
# Útil para entornos de desarrollo o test.
# ⚠️  EJECUTAR SOLO EN DESARROLLO

DROP TABLE IF EXISTS tramites_historial CASCADE;
DROP TABLE IF EXISTS tramites CASCADE;
DROP TABLE IF EXISTS usuarios CASCADE;
DROP TABLE IF EXISTS ciudadanos CASCADE;

DROP TYPE  IF EXISTS "MessageType" CASCADE;
DROP TYPE  IF EXISTS "UserRole"    CASCADE;
