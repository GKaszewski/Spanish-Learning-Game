public interface ISaveStorage
{
    void Write(string key, string data);
    string Read(string key);
    bool Exists(string key);
}
