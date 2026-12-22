using UnityEngine;

// 화면과 입력에 독립적인 한 판의 상태와 정답 규칙.
internal sealed class PuzzleBoard72
{
    public const int Columns = 3, Rows = 2, Count = Columns * Rows;
    readonly int[] _order = new int[Count];
    readonly bool[] _placed = new bool[Count];
    public int Score { get; private set; }

    public PuzzleBoard72()
    {
        for (int i = 0; i < Count; i++) _order[i] = i;
        bool shuffled = false;
        for (int i = Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            shuffled |= i != j;
            (_order[i], _order[j]) = (_order[j], _order[i]);
        }
        if (!shuffled) (_order[0], _order[1]) = (_order[1], _order[0]);
    }

    public int Home(int piece) => _order[piece];
    public bool IsPlaced(int piece) => _placed[piece];

    public bool TryPlace(int piece, int slot)
    {
        if (piece != slot || _placed[piece]) return false;
        _placed[piece] = true;
        Score++;
        return true;
    }
}
