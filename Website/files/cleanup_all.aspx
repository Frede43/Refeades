<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="cleanup_all.aspx.cs" Inherits="Website.files.cleanup_all" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Cleanup All Missing Files</title>
    <link href="../css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { padding: 20px; }
        .error { color: red; }
        .success { color: green; }
        .warning { color: orange; }
        table { margin-top: 20px; }
        td { padding: 8px; }
        .card { margin-bottom: 20px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>🧹 Nettoyage Complet - Fichiers Manquants</h1>

            <div class="alert alert-info">
                <strong>This tool will:</strong>
                <ul>
                    <li>Identify all references to missing files in the database</li>
                    <li>Remove invalid entries like "No Image"</li>
                    <li>Clean up broken image references</li>
                </ul>
            </div>

            <div class="card">
                <div class="card-header">
                    <h3>🔍 Partenaires</h3>
                </div>
                <div class="card-body">
                    <asp:Label ID="lblPartnerResult" runat="server" Text=""></asp:Label>
                    <table class="table table-sm" id="tblPartners">
                        <thead>
                            <tr>
                                <th>Nom</th>
                                <th>Logo</th>
                                <th>Statut</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptPartners" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("PARTEN_name") %></td>
                                        <td><%# Eval("logo") %></td>
                                        <td>
                                            <asp:Label CssClass='<%# (bool)Eval("IsValid") ? "success" : "error" %>' 
                                                Text='<%# (bool)Eval("IsValid") ? "✓ Valid" : "✗ Invalid" %>'>
                                            </asp:Label>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                    <asp:Button ID="btnCleanupPartners" runat="server" Text="Nettoyer les partenaires" 
                        CssClass="btn btn-danger" OnClick="btnCleanupPartners_Click" />
                </div>
            </div>

            <div class="card">
                <div class="card-header">
                    <h3>🎬 Actualizações de Páginas</h3>
                </div>
                <div class="card-body">
                    <asp:Label ID="lblPageResult" runat="server" Text=""></asp:Label>
                    <asp:Button ID="btnCleanupPages" runat="server" Text="Nettoyer les paramètres de site" 
                        CssClass="btn btn-warning" OnClick="btnCleanupPages_Click" />
                </div>
            </div>

            <div style="margin-top: 20px;">
                <asp:Button ID="btnRefresh" runat="server" Text="🔄 Actualiser" CssClass="btn btn-primary" OnClick="btnRefresh_Click" />
            </div>
        </div>
    </form>
</body>
</html>
