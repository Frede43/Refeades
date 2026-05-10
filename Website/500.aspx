<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/PageMaster.Master" CodeBehind="500.aspx.cs" Inherits="Website._500" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="error-page d-flex align-items-center flex-wrap justify-content-center pd-20">
		<div class="pd-10">
			<div class="error-page-wrap text-center">
				<h1>500</h1>
				<h3>Erreur : 500 Erreur inattendue</h3>
				<p>Une erreur s'est produite et votre demande n'a pas pu être complétée...<br>Soit vérifiez l'URL</p>
				<div class="pt-20 mx-auto max-width-200">
					<a href="files/dashboard.aspx" class="btn btn-primary btn-block btn-lg">Retour</a>
				</div>
			</div>
		</div>
	</div>
	</asp:Content>