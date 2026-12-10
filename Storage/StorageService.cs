using Microsoft.EntityFrameworkCore;
using Music.Api;
using Music.Api.Api;
using System;
using System.Collections.Generic;
using System.Text;

namespace Storage;

public class StorageService : DbContext
{

    public StorageService()
    {
        DbPath = "music.db";
    }

    public object DbPath { get; private set; }

    public DbSet<MediaItem> MediaItems { get; private set; }
    public DbSet<WAVolume> Volume { get; private set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlite($"Data Source={DbPath}");
    }

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    base.OnModelCreating(modelBuilder);
    //    modelBuilder.Entity<MediaItem>()
    //        .HasNoKey();
    //}

}
