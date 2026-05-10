<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/PageMaster.Master" CodeBehind="403.aspx.cs" Inherits="Website._403" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="error-page d-flex align-items-center flex-wrap justify-content-center pd-20">
		<div class="pd-10">
			<div class="error-page-wrap text-center">
				<h1>403</h1>
				<h3>Erreur : Accès Interdit</h3>
				<p>Désolé, l'accès à cette ressource sur le serveur est refusé.<br>Soit vérifiez l'URL</p>
				<div class="pt-20 mx-auto max-width-200">
					<a href="files/dashboard.aspx" class="btn btn-primary btn-block btn-lg">Retour</a>
				</div>
			</div>
		</div>
	</div>
	</asp:Content>