using UnityEngine;
using System.IO; // Rất quan trọng: Thêm thư viện này để xử lý File

public class SaveManager : MonoBehaviour
{
    private string saveFilePath;

    public static SaveManager Instance;

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }

        else
        {
            Destroy(gameObject);
        }
    }


    void Start()
    {

        saveFilePath = Path.Combine(Application.persistentDataPath, "gamedata.json");
        Debug.Log("Save file path: " + saveFilePath);
    }


    public void SaveData(GameData data)
    {

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(saveFilePath, json);
        Debug.Log("Game data saved to " + saveFilePath);
    }

    public GameData LoadData()
    {
        // Kiểm tra xem file có tồn tại không
        if (File.Exists(saveFilePath))
        {
            // 1. Đọc toàn bộ nội dung text từ file
            string json = File.ReadAllText(saveFilePath);

            // 2. Chuyển chuỗi JSON ngược lại thành đối tượng GameData
            GameData data = JsonUtility.FromJson<GameData>(json);

            Debug.Log("Game data loaded.");
            return data;
        }
        else
        {
            Debug.Log("No save file found. Creating new data.");
            return new GameData();
        }
    }
}