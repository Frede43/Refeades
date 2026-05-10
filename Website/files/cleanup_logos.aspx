<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="cleanup_logos.aspx.cs" Inherits="Website.files.cleanup_logos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Cleanup Missing Logos</title>
    <link href="../css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { padding: 20px; }
        .error { color: red; }
        .success { color: green; }
        .warning { color: orange; }
        table { margin-top: 20px; }
        td { padding: 8px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Logo Cleanup Tool</h1>
            <asp:Label ID="lblResult" runat="server" Text=""></asp:Label>

            <h3>Logos enregistrés en base de données:</h3>
            <table class="table">
                <thead>
                    <tr>
                        <th>Partenaire</th>
                        <th>Fichier Logo</th>
                        <th>Statut</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptLogos" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("PARTEN_name") %></td>
                                <td><%# Eval("logo") %></td>
                                <td>
                                    <asp:Label CssClass='<%# (bool)Eval("FileExists") ? "success" : "error" %>' 
                                        Text='<%# (bool)Eval("FileExists") ? "✓ Existe" : "✗ Manquant" %>'>
                                    </asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

            <div style="margin-top: 20px;">
                <asp:Button ID="btnCleanup" runat="server" Text="Supprimer les références aux fichiers manquants" 
                    CssClass="btn btn-danger" OnClick="btnCleanup_Click" />
                <asp:Button ID="btnRefresh" runat="server" Text="Actualiser" CssClass="btn btn-primary" OnClick="btnRefresh_Click" />
            </div>
        </div>
    </form>
</body>
</html>
