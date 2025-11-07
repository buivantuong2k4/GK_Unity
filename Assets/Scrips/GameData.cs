
[System.Serializable] //Cho phép dữ liệu được tuần tự hóa
public class GameData
{
    public int highScore;
    public int lastScore;

    //contructor Được gọi khi tạo đối tượng mới bằng new GameData()
    public GameData()
    {
        highScore = 0;
        lastScore = 0;
    }
}