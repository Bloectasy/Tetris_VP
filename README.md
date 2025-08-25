# Tetris WinForms - Документација на проектната задача

# 1. Објаснување на проблемот

Проектот претставува имплементација на класична игра **Tetris**. Играта е аркадна и се базира на тоа што играчот управува со блокови (Tetromino), кои паѓаат од врвот на екранот. Целта е да се пополнат редици без празни места; кога една редица е целосно пополнета, таа се брише и играчот добива поени.

#### Функционалности на апликацијата:
- Прикажување на игралиштето со тековни и наредни блокови.
- Контрола на блоковите со тастатура (лево, десно, ротирање, забрзано паѓање).
- Почетен екран и екран за губење (game over).
- Можност за задржување на блок за подоцнежна употреба (hold).

#### За играчите:  
Играчот користи стрелките и други копчиња за да позиционира и ротира блоковите. Играта завршува кога блоковите ќе стигнат до врвот на игралиштето.

#### Текстури:
За текстури е искористена pixel-art алатка [Aseprite](https://www.aseprite.org).

---

# 2. Структури што се користат во играта

## `Grid` (двомерен низ)
```csharp
public int[,] Grid { get; set; } = new int[20, 10];
```
Чува состојбата на игралиштето: 0 → празно, број → фиксиран Tetromino.

Димензија: 20 реда × 10 колони.

Се користи за проверка на колизии, бришење редици и прикажување.

## `Tetromino` класа
```csharp

public class Tetromino
{
    public int[,] Shape { get; private set; }
    public TetrominoType Type { get; private set; }
}
```
Shape: 2D низ која ја опишува формата на блокот (1 → дел од блокот, 0 → празно).

Type: Тип на Tetromino (I, O, T, S, Z, J, L).

Методи: RotateClockwise() и RotateCounterClockwise().

## `CurrentPiece` и `GhostPiece`
```csharp
public Tetromino CurrentPiece { get; set; }
public Tetromino GhostPiece { get; set; }
public Point CurrentPosition { get; set; }
public Point GhostPosition { get; set; }
```
CurrentPiece: Тековен блок кој играчот контролира.

GhostPiece: Приказ на местото каде CurrentPiece би паднал при HardDrop.

CurrentPosition и GhostPosition: Координати (x, y) на горниот лев агол на блокот.

## `HoldPiece`

```csharp
public Tetromino HoldPiece { get; set; }
public bool CanHold { get; set; } = true;
```

Чува еден Tetromino кој играчот може да го задржи за подоцна.

CanHold проверува дали може да се користи Hold.

## `nextPieces` (Queue)
```csharp
private readonly Queue<Tetromino> nextPieces = new Queue<Tetromino>();
```
Чува ред на наредни блокови.

Се користи за прикажување на следниот блок и генерација на случаен редослед.

## `Score`
```csharp
public int Score { get; set; } = 0;
```

Чува вкупен број поени.

Се ажурира преку ClearLines().

# 3. Пример на функција од `GameManager`
Функција: `ClearLines()`

```csharp
public void ClearLines()
{
    int linesCleared = 0;
    for (int y = 19; y >= 0; y--)
    {
        bool full = true;
        for (int x = 0; x < 10; x++)
            if (Grid[y, x] == 0) { full = false; break; }

        if (full)
        {
            linesCleared++;
            for (int row = y; row > 0; row--)
                for (int col = 0; col < 10; col++)
                    Grid[row, col] = Grid[row - 1, col];
            for (int col = 0; col < 10; col++)
                Grid[0, col] = 0;

            y++;
        }
    }
    if (linesCleared > 0)
        Score += linesCleared * 100 * linesCleared;
}
```
#### Објаснување:

Проверка на секој ред дали е целосно пополнет.
Ако редицата е полна, се брише и се поместуваат сите горни редици надолу.
Горниот ред се чисти (поставува на 0).
Поени се пресметуваат во зависност од бројот на избришани редици.

## 4. Упатство за играње
Стрелка лево / десно – поместување на фигурата.

Стрелка горе – ротирање на фигурата.

Стрелка долу – забрзано паѓање.

Space – Hard Drop (веднаш паѓање на фигурата).

C – задржување на фигурата (Hold).

Z - ротирање на фигурата на обратната страна.