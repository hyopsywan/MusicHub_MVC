using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Models;

namespace MusicHub_MVC.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Amizade> Amizade { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<ArtistaRedeSocial> ArtistaRedeSocial { get; set; }

    public virtual DbSet<Avaliacao> Avaliacao { get; set; }

    public virtual DbSet<Categoria> Categoria { get; set; }

    public virtual DbSet<Denuncia> Denuncia { get; set; }

    public virtual DbSet<Estatistica> Estatistica { get; set; }

    public virtual DbSet<Favorito> Favorito { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Ouvinte> Ouvinte { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<PlaylistMusica> PlaylistMusica { get; set; }

    public virtual DbSet<Reproducao> Reproducao { get; set; }

    public virtual DbSet<SegueArtista> SegueArtista { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=MusicHubDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador);

            entity.Property(e => e.IdAdministrador).ValueGeneratedNever();

            entity.HasOne(d => d.IdAdministradorNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Administrador_Usuario");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum);

            entity.Property(e => e.CapaAlbum)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeAlbum).HasMaxLength(100);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Artista");
        });

        modelBuilder.Entity<Amizade>(entity =>
        {
            entity.HasKey(e => new { e.IdOuvinte, e.IdAmigo });

            entity.Property(e => e.DataAmizade)
                .HasDefaultValueSql("(getdate())", "DF_Amizade_Data")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdAmigoNavigation).WithMany(p => p.AmizadeIdAmigoNavigation)
                .HasForeignKey(d => d.IdAmigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Amizade_Amigo");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.AmizadeIdOuvinteNavigation)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Amizade_Ouvinte");
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista);

            entity.HasIndex(e => e.NomeArtista, "UQ_Artista_Nome").IsUnique();

            entity.Property(e => e.IdArtista).ValueGeneratedNever();
            entity.Property(e => e.NomeArtista).HasMaxLength(100);

            entity.HasOne(d => d.IdArtistaNavigation).WithOne(p => p.Artista)
                .HasForeignKey<Artista>(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Artista_Usuario");
        });

        modelBuilder.Entity<ArtistaRedeSocial>(entity =>
        {
            entity.HasKey(e => e.IdRedeSocial).HasName("PK__ArtistaR__7DCA4B5D92EB8B4F");

            entity.Property(e => e.UrlRede)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.ArtistaRedeSocial)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ArtistaRedeSocial_Artista");
        });

        modelBuilder.Entity<Avaliacao>(entity =>
        {
            entity.HasKey(e => e.IdAvaliacao);

            entity.HasIndex(e => new { e.IdOuvinte, e.IdMusica }, "UQ_Avaliacao_OuvinteMusica").IsUnique();

            entity.Property(e => e.Comentario).HasMaxLength(500);
            entity.Property(e => e.DataAvaliacao)
                .HasDefaultValueSql("(getdate())", "DF_Avaliacao_Data")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.Avaliacao)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Avaliacao_Musica");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Avaliacao)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Avaliacao_Ouvinte");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria);

            entity.HasIndex(e => e.NomeCategoria, "UQ_Categoria_Nome").IsUnique();

            entity.Property(e => e.CaminhoImagem)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeCategoria).HasMaxLength(50);
        });

        modelBuilder.Entity<Denuncia>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UsuarioId)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Motivo)
                .HasMaxLength(200);

            entity.Property(e => e.Descricao)
                .HasMaxLength(500);

            entity.Property(e => e.DataDenuncia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Pendente");
        });

        modelBuilder.Entity<Estatistica>(entity =>
        {
            entity.HasKey(e => e.IdEstatistica);

            entity.HasIndex(e => e.IdUsuario, "UQ_Estatistica_Usuario").IsUnique();

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Estatistica)
                .HasForeignKey<Estatistica>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Estatistica_Usuario");
        });

        modelBuilder.Entity<Favorito>(entity =>
        {
            entity.HasKey(e => new { e.IdOuvinte, e.IdMusica });

            entity.Property(e => e.DataFavorito)
                .HasDefaultValueSql("(getdate())", "DF_Favorito_Data")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.Favorito)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Favorito_Musica");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Favorito)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Favorito_Ouvinte");
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica);

            entity.Property(e => e.Descricao).HasMaxLength(500);
            entity.Property(e => e.NomeMusica).HasMaxLength(100);

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("FK_Musica_Album");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Artista");

            entity.HasMany(d => d.IdCategoria).WithMany(p => p.IdMusica)
                .UsingEntity<Dictionary<string, object>>(
                    "MusicaCategoria",
                    r => r.HasOne<Categoria>().WithMany()
                        .HasForeignKey("IdCategoria")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MusicaCategoria_Categoria"),
                    l => l.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_MusicaCategoria_Musica"),
                    j =>
                    {
                        j.HasKey("IdMusica", "IdCategoria");
                    });
        });

        modelBuilder.Entity<Ouvinte>(entity =>
        {
            entity.HasKey(e => e.IdOuvinte);

            entity.Property(e => e.IdOuvinte).ValueGeneratedNever();

            entity.HasOne(d => d.IdOuvinteNavigation).WithOne(p => p.Ouvinte)
                .HasForeignKey<Ouvinte>(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ouvinte_Usuario");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist);

            entity.Property(e => e.CapaPlaylist)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())", "DF_Playlist_Data")
                .HasColumnType("datetime");
            entity.Property(e => e.NomePlaylist).HasMaxLength(100);
            entity.Property(e => e.Privada).HasDefaultValue(false);

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Ouvinte");
        });

        modelBuilder.Entity<PlaylistMusica>(entity =>
        {
            entity.HasKey(e => new { e.IdPlaylist, e.IdMusica });

            entity.Property(e => e.DataAdicao)
                .HasDefaultValueSql("(getdate())", "DF_PlaylistMusica_Data")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistMusica_Musica");

            entity.HasOne(d => d.IdPlaylistNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdPlaylist)
                .HasConstraintName("FK_PlaylistMusica_Playlist");
        });

        modelBuilder.Entity<Reproducao>(entity =>
        {
            entity.HasKey(e => e.IdReproducao);

            entity.HasIndex(e => new { e.IdOuvinte, e.DataReproducao }, "IX_Reproducao_Ouvinte_Data").IsDescending(false, true);

            entity.Property(e => e.DataReproducao)
                .HasDefaultValueSql("(getdate())", "DF_Reproducao_Data")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.Reproducao)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reproducao_Musica");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Reproducao)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reproducao_Ouvinte");
        });

        modelBuilder.Entity<SegueArtista>(entity =>
        {
            entity.HasKey(e => new { e.IdOuvinte, e.IdArtista });

            entity.Property(e => e.DataSeguida)
                .HasDefaultValueSql("(getdate())", "DF_SegueArtista_Data")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.SegueArtista)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SegueArtista_Artista");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.SegueArtista)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SegueArtista_Ouvinte");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.Property(e => e.Bio)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.CaminhoFotoBanner)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CaminhoFotoPerfil)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Localizacao)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Pronomes)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.Property(e => e.Bio)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())", "DF_Usuario_DataCadastro")
                .HasColumnType("datetime");

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Localizacao)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NomeCivil).HasMaxLength(100);
            entity.Property(e => e.NomeUsuario).HasMaxLength(100);
            entity.Property(e => e.Pronomes)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Telefone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
