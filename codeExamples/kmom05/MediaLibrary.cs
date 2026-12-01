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
        this.Load();
    }

    public bool Add(List<string> mediaData)
    {
        IMedia? media = MediaFactory.CreateMedia(mediaData);
        bool addOk = false;

        if (media != null)
        {
            this._mediaList.Add(media);
            addOk = true;
        }
        
        return addOk;
    }

    // Returns a list of prompts for the media type "type"
    // For example the media type "PODCAST"
    public static List<string> MediaPrompts(string type)
    {
        return MediaFactory.MediaPrompts(type);
    }

    public bool Remove(int number)
    {
        bool removeOk = false;

        if (this.IsValidNumber(number))
        {
            this._mediaList.RemoveAt(number - 1);
            removeOk = true;
        }
        
        return removeOk;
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
        string playResult = "";

        if (this.IsValidNumber(number))
        {
            playResult = this._mediaList[number - 1].Play();
        }
        
        return playResult;
    }

    public bool Rate(int number, int rating)
    {
        bool rateOk = false;

        if (this.IsValidNumber(number) && this._mediaList[number - 1] is IRateable rateable)
        {
            rateOk = rateable.Rate(rating);
        }
        
        return rateOk;
    }

    private void Load()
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
