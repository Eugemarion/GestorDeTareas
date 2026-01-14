# GestorDeTareas — C# Console App

Aplicación de consola desarrollada en C# para gestionar tareas, enfocada en **estados**, **prioridades**, **fechas límite** y **reglas de negocio reales**.  
Proyecto orientado a practicar lógica de negocio, enums, manejo de fechas y LINQ.

## Tecnologías
- C# (.NET)
- Aplicación de Consola
- LINQ

## Funcionalidades
- Crear tareas
- Listar tareas
- Editar tareas
- Cambiar estado de tareas
- Eliminar tareas
- Orden inteligente de tareas
- Detección de tareas vencidas

## Estados de tareas
Las tareas pueden tener los siguientes estados:
- Pendiente
- En Progreso
- Completada

El estado se gestiona de forma explícita y no se eliminan tareas para representar su finalización.

## Reglas de negocio implementadas
- Las tareas no se eliminan para “completarse”, se **cambia su estado**
- Las tareas se ordenan por:
  1. Estado (Pendiente → En Progreso → Completada)
  2. Prioridad (Alta → Media → Baja)
- Una tarea se considera vencida si:
  - Tiene fecha límite
  - La fecha límite es anterior a la fecha actual
  - No está completada

## Estructura del proyecto
- `Tarea.cs` → Modelo de dominio
- `TareaRepository.cs` → Gestión de tareas y reglas de negocio
- `Program.cs` → Interfaz de usuario por consola (menú)

Separación clara entre:
- **Interfaz de usuario**
- **Reglas de negocio**
- **Gestión de datos en memoria**


Crear tarea:
