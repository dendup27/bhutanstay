namespace BhutanStay.IDal.Exceptions;

public static class TimeStampExtensions
{
    public static bool Matches(this byte[] stamp1, byte[] stamp2)
    {
        if (stamp1 != null && stamp2 != null)
        {
            if (stamp1.Length == stamp2.Length)
            {
                for (var i = 0; i < stamp1.Length; i++)
                    if (!stamp1[i].Equals(stamp2[i]))
                        return false;
                return true;
            }
        }

        return false;
    }
}