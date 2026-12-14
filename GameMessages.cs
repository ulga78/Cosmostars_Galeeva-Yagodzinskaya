public static class GameMessages
{
    public const string GameTitle = "DEADLINE ESCAPE";
    public const string MenuHeading = "Последний рывок перед каникулами!";
    public const string MenuDescription = "Красотулечка, у тебя всего 60 секунд, чтобы собрать всё необходимое и сбежать из Канатного цеха.\n\n10 предметов. 3 дедлайна. 1 шанс на новогоднее чудо.\n\nУспей до сессии. Или хотя бы до Нового года";
    public const string StartButton = "НАЧАТЬ ИГРУ";
    public const string MenuHint = "WASD / ARROWS · COLLECT 10 ITEMS · ESCAPE";

    public const string Coffee = "Кофеин зачислен. GPA + моральный дух!";
    public const string Tangerine = "Новогоднее настроение: +100%";
    public const string MacBook = "Твоя курсовая теперь всегда с тобой. К сожалению";
    public const string Headphones = "Шум дедлайнов успешно заглушён";
    public const string StudentPass = "Ты официально существуешь в системе";
    public const string Tote = "Корпоративная идентичность получена";
    public const string Capital = "Капитал накоплен. Осталось накопить силы";
    public const string LivingWord = "Слово живое. Дедлайн тоже";
    public const string WriteLess = "Минус 30 страниц курсовой. Условно";
    public const string Olivier = "Главный дедлайн закрыт. Салат найден!";

    public static readonly string[] DeadlineHits =
    {
        "Дедлайн настиг. Как неожиданно!",
        "Минус жизнь. Преподаватель уже проверяет",
        "Три пропуска дедлайна. Академический отпуск?"
    };

    public const string HalfCollected = "Половина зачётов автоматом. Почти";
    public const string AllCollected = "Все долги закрыты. Даже моральные";
    public const string FifteenSeconds = "Время сдавать. В прямом смысле";
    public const string FiveSeconds = "Научный руководитель уже в сети";
    public const string OneLife = "Последняя попытка. Не подведи кафедру";

    public const string VictoryLabel = "VICTORY";
    public const string VictoryHeading = "СЕССИЯ ЗАКРЫТА!";
    public const string VictoryBody = "Ты собрал все 10 предметов и выбрался из Канатного цеха!\n\nВсе зачёты сданы, долги закрыты, мандарины на месте.\n\nКрасотулечка официально уходит на каникулы";
    public const string VictoryCaption = "HSE STUDENT STATUS: HOLIDAY MODE";
    public const string VictoryButton = "ИГРАТЬ ЕЩЁ РАЗ";

    public const string IncompleteLabel = "INCOMPLETE";
    public const string IncompleteHeading = "ДИПЛОМ НА КАНИКУЛЫ";
    public const string IncompleteBody = "Ты добрался до выхода, но не собрал все предметы.\n\nДиплом почти готов. Осталось всего ничего.\n\nКрасотулечка отправляется на каникулы с академическими долгами";
    public const string IncompleteButton = "ПОПРОБОВАТЬ ЕЩЁ РАЗ";

    public const string GameOverLabel = "GAME OVER";
    public const string GameOverBody = "Дедлайны победили.\n\nКрасотулечка не пережила эту сессию.\n\nУвидимся в следующем учебном году. Если отчисление не придёт раньше";
    public const string TimeExpiredReason = "Время вышло. Дедлайн закрыт, ты нет";
    public const string NoLivesReason = "Все жизни потрачены. Система не выдержала";
    public const string GameOverButton = "НАЧАТЬ ЗАНОВО";

    public static string GetCollectibleMessage(string id)
    {
        switch (id)
        {
            case "coffee": return Coffee;
            case "tangerine": return Tangerine;
            case "macbook": return MacBook;
            case "headphones": return Headphones;
            case "pass": return StudentPass;
            case "tote": return Tote;
            case "capital": return Capital;
            case "living-word": return LivingWord;
            case "write-less": return WriteLess;
            case "olivier": return Olivier;
            default: return "Предмет зачтён. Почти каникулы!";
        }
    }
}
