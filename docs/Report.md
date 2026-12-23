# Практическая работа • Дисплей сборщика заказов «Городская Еда»
Вариант 24. Цель работы — реализовать цикл обработки заказа от поступления до передачи курьеру в Windows Forms.

## Таблица связей
В Events.cs анонимные обработчики вызывают указанные методы. Run перехватывает ошибки и выводит сообщение внизу формы.

Элемент | Событие | Метод | Результат
---|---|---|---
MainForm | KeyDown | Shortcut | Выбор команды до обработки дочерним элементом
tbCode | KeyPress | CodePress | Фильтр цифр и управляющих символов
lbOrders | SelectedIndexChanged | Render | Обновление состава и комментария
btnFind | Click | Search | Поиск по номеру
btnAdd | Click | AddOrder | Новый заказ, сигнал и анимация
btnCancel | Click | CancelOrder | Отмена после подтверждения
btnNext | Click | Advance | Следующий статус
btnPlus | Click | Change(1) | Добавление порции
btnMinus | Click | Change(-1) | Удаление порции
btnHelp | Click | Guide | Показ и закрытие инструкции
tmrAnimation | Tick | Animate | Кадр и остановка
MainForm | FormClosed | Dispose | Освобождение таймера, звука и изображения
