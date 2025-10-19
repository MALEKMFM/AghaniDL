using AghaniDL.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AghaniDL.Data
{
    public class Database
    {
        private readonly SQLiteAsyncConnection _db;
        public Database(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Playlist>().Wait();
            _db.CreateTableAsync<Track>().Wait();
        }

        // Playlsit ops
        public Task<int> AddPlaylistAsync(Playlist p) => _db.InsertAsync(p);
        public Task<List<Playlist>> GetPlayListsAsync() => _db.Table<Playlist>().ToListAsync();

        public Task<int> AddTrackAsync(Track t) => _db.InsertAsync(t);
        public Task<List<Track>> GetTrackByPlaylistAsync(int playListId) =>
            _db.Table<Track>().Where(t => t.PlaylistId == playListId).ToListAsync();
    }
}
