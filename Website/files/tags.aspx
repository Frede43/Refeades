<%@ Page Title="Tags" ValidateRequest="false" Language="C#" MasterPageFile="~/files/OfficeMaster.Master" AutoEventWireup="true" CodeBehind="tags.aspx.cs" Inherits="Website.files.tags" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="pd-20 card-box mb-30">
        <section class="ftco-section contact-section">
            <div class="container">

                <div class="row block-9 justify-content-center mb-5">
                    <div class="col-md-12 mb-md-5">
                        <h2 class="text-center">Tags</h2>
                        <asp:Label ID="msg_succes" runat="server" Text="Execution Reussie pour cette Opération"></asp:Label>

                        <asp:Label ID="msg_error" runat="server" class="form-control-label" Text="Echec d'Execution pour cette Opération"></asp:Label>

                        <div class="form-group row">
                            <label class="col-sm-12 col-md-2 col-form-label">Tag *</label>
                            <div class="col-sm-12 col-md-10">
                                <input type="text" id="txt_nm" runat="server" required="required" class="form-control">
                            </div>
                        </div>


                    </div>
                    <div class="form-group row">
                        <button class="btn btn-primary py-3 px-5" runat="server" id="bntenreg" type="button" onserverclick="btn_enreg_ServerClick"><i class="fa fa-fw fa-lg fa-check-circle"></i>Enregistrer</button>&nbsp;&nbsp;&nbsp;
                  <a class="btn btn-danger py-3 px-5" href="listtags.aspx"><i class="fa fa-fw fa-lg fa-times-circle"></i>Retour à la Liste</a>

                    </div>

                    <div class="col-md-4 mb-md-5">
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
