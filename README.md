# CafePatterns — Decorator & Facade Patterns (C#)

Описание проекта

Данный проект демонстрирует практическое применение структурных паттернов проектирования **Decorator (Декоратор)** и **Facade (Фасад)** на языке программирования **C#** в среде **.NET**.

Проект состоит из двух логических частей:

* Система оформления напитков в кафе с использованием паттерна **Decorator**
* Управление домашним кинотеатром с использованием паттерна **Facade**

---

# ЧАСТЬ 1 — Паттерн Decorator (Кафе)

# Возможности:

* Базовый напиток: `Coffee`
* Динамическое добавление ингредиентов:

  * Milk
  * Sugar
  * Chocolate
  * Vanilla
  * Cinnamon
* Каждая добавка изменяет:

  * итоговую цену
  * описание напитка

# Пример:


Coffee → Milk → Sugar → Chocolate → Vanilla → Cinnamon


# Пример вывода:


Coffee : 50
Coffee, Milk : 60
Coffee, Milk, Sugar : 65
Coffee, Milk, Sugar, Chocolate : 80
Coffee, Milk, Sugar, Chocolate, Vanilla, Cinnamon : 100


---

# ЧАСТЬ 2 — Паттерн Facade (Домашний кинотеатр)

# Подсистемы:

* AudioSystem — управление звуком
* VideoProjector — управление видео
* LightingSystem — управление освещением

# Фасад:

`HomeTheaterFacade` предоставляет упрощённый интерфейс:

* `WatchMovie()` — запуск фильма
* `EndMovie()` — завершение просмотра

# Пример работы:


Preparing to watch a movie...
Lights are dimmed
Projector is ON
Video source set to HDMI
Audio system is ON
Volume set to 15
Movie started!


---

# Запуск проекта

В терминале:

bash
dotnet build
dotnet run


---

# 📚 Назначение проекта

Проект выполнен в рамках учебной лабораторной работы по теме:

> **Структурные паттерны проектирования: Decorator и Facade**

