# CarService - ASP.NET MVC приложение

Учебен проект за сервиз на BMW, създаден с .NET Framework 4.5.1.

# Основни функции:
- Добавяне и показване на коментари
- Филтриране по име
- Галерия със снимки
- Файлове за сваляне (PDF)

# Технологии:
- ASP.NET MVC 5
- Entity Framework 6
- LocalDB / SQL Server Express

# Инструкции за стартиране на проекта

1. **Изисквания:**
   - Visual Studio 2022 (или поне 2015+)
   - .NET Framework 4.5.1 или по-нов
   - LocalDB (инсталира се автоматично с Visual Studio)
   - SQL Server Object Explorer (за разглеждане на базата)

2. **Стъпки за стартиране:**

   1. Клонирай проекта:
      ```
      git clone https://github.com/ТВОЕТО_ПОТРЕБИТЕЛСКО_ИМЕ/CarService.git
      ```
   2. Отвори решението (`.sln`) с Visual Studio
   
   3. Ctrl + F5

3. **Базата данни:**
   - Проектът използва LocalDB (SQL Server Express)
   - Entity Framework автоматично създава база при първото стартиране
   - Име на базата: `CarServiceDB`
   - Таблица с коментари: `Comments`
   - Можеш да я разглеждаш чрез **SQL Server Object Explorer** във Visual Studio



 **Важно:**
   - Ако имаш проблем с базата, провери дали имаш активен `(LocalDB)\MSSQLLocalDB` инстанс
   - При нужда стартирай проекта веднъж, за да се създаде базата

