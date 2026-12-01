namespace MiniStream.src;

public class MediaLibrary
{
    private const char SEPARATOR = ';';

    private List<IMedia> _mediaList;
    private string _fileName;

    public MediaLibrary(string fileName)
    {
        this._mediaList = new List<IMedia>();
        this._fileName = fileName;
    }

    public void Add(IMedia media)
    {
        this._mediaList.Add(media);
    }

    public bool Add(List<string> mediaData)
    {
        IMedia? media = MediaFactory.CreateMedia(mediaData);

        if (media == null)
        {
            return false;
        }
        this._mediaList.Add(media);
        
        return true;
    }

    public bool Remove(int number)
    {
        if (!this.IsValidNumber(number))
        {
            return false;
        }
        this._mediaList.RemoveAt(number - 1);
        
        return true;
    }

    public int GetCount()
    {
        return this._mediaList.Count;
    }

    public string GetAllInformation()
    {
        string result = "";

        for (int i = 0; i < this._mediaList.Count; i++)
        {
            result += $"{i + 1}. {this._mediaList[i].GetInformation()}{Environment.NewLine}";
        }
        
        return result;
    }

    public string Play(int number)
    {
        if (!this.IsValidNumber(number))
        {
            return "";
        }
        
        return this._mediaList[number - 1].Play();
    }

    public bool Rate(int number, int rating)
    {
        if (!this.IsValidNumber(number))
        {
            return false;
        }
        if (this._mediaList[number - 1] is IRateable rateable)
        {
            return rateable.Rate(rating);
        }
        
        return false;
    }

    public void Load()
    {
        string[] lines = FileHandler.ReadFromFile(this._fileName);

        foreach (string line in lines)
        {
            this.Add(new List<string>(line.Split(SEPARATOR)));
        }
    }

    public void Save()
    {
        string[] lines = new string[this._mediaList.Count];
        
        for (int i = 0; i < this._mediaList.Count; i++)
        {
            lines[i] = this._mediaList[i].ToFileFormat();
        }
        FileHandler.SaveToFile(this._fileName, lines);
    }

    private bool IsValidNumber(int number)
    {
        return number >= 1 && number <= this._mediaList.Count;
    }
}
