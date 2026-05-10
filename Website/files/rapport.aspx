<%@ Page Title="Rapport" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="rapport.aspx.cs" Inherits="Website.files.rapport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="pd-20 card-box mb-30">
    <section class="ftco-section contact-section">
        <div class="container">

            <div class="row block-9 justify-content-center mb-5">
                <div class="col-md-12 mb-md-5">
                    <h2 class="text-center">Rapports</h2>
                    <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>

                    <asp:Label ID="msg_error" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>

                    <div class="form-group row" runat="server" visible="false">
                        <label  class="col-sm-12 col-md-2 col-form-label">Nom du domaine d'intervention *</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_categ_bog" runat="server" data-parsley-trigger="change" autocomplete="off" class="form-control">
                            <asp:ListItem Value="-1">Selectionner le domaine d'intervention</asp:ListItem>

                        </asp:DropDownList>
                    </div></div>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Titre du Rapport *</label>
                         <div class="col-sm-12 col-md-10">
                        <input class="form-control" runat="server" id="txt_titre" type="text" placeholder="Titre du Rapport" autocomplete="off">
                    </div></div>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Date de Publication *</label>
                         <div class="col-sm-12 col-md-10">
                        <input id="txt_date" runat="server" type="date" data-parsley-trigger="change" placeholder="xxxxxx@gmail.com" autocomplete="off" class="form-control">
                    </div></div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Status du Rapport*</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:DropDownList ID="drpd_status" runat="server" data-parsley-trigger="change" autocomplete="off" class="form-control">
                            <asp:ListItem Value="publié">Publié</asp:ListItem>
                            <asp:ListItem Value="en attente">En Attente</asp:ListItem>
                        </asp:DropDownList>

                    </div></div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Auteur *</label>
                         <div class="col-sm-12 col-md-10">
                        <input id="txt_auteur" runat="server" type="text" data-parsley-trigger="change" placeholder="Auteur" autocomplete="off" class="form-control">
                    </div></div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Photo de Couverture *</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:FileUpload ID="file_upd" data-parsley-trigger="change" placeholder="Enter user name" autocomplete="off" class="form-control" runat="server" />
                             </div>
                    </div>

                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Document du Rapport (*.pdf) *</label>
                         <div class="col-sm-12 col-md-10">
                        <asp:FileUpload ID="file_upd2" data-parsley-trigger="change" placeholder="Enter user name" autocomplete="off" class="form-control" runat="server" />

                    </div></div>
                    <div class="form-group row">
                        <label  class="col-sm-12 col-md-2 col-form-label">Résumé du Rapport *</label>
                         <div class="col-sm-12 col-md-10">
                                <textarea id="txt_resume" runat="server" class="textarea_editor form-control border-radius-0" placeholder="Description"  data-parsley-trigger="change"></textarea>
             
                    </div></div>
                    <div class="form-group row">
                        <button class="btn btn-primary py-3 px-5" runat="server" id="btn_enreg" type="button" onserverclick="btn_enreg_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;<a class="btn btn-danger py-3 px-5" href="listrapport.aspx"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour à la Liste</a>

                    </div>
                </div>
                <div class="col-md-4 mb-md-5">
                </div>
            </div>
        </div>
    </section>
            </div>
</asp:Content>
