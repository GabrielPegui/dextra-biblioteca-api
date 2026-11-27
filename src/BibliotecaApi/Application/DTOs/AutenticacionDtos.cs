namespace BibliotecaApi.Application.DTOs;

public sealed record SolicitarTokenDto(string Usuario, string Clave);

public sealed record TokenDto(string Token, string Rol, DateTime ExpiraEn);
