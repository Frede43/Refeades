<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="rapports.aspx.cs" Inherits="Website.rapports" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <!-- Page Header Start -->
        <div class="container-fluid page-header py-5" runat="server" id="sectreport" style="background-image: url('images/bg_1.jpg');">
            <div class="container text-center py-5">
                <h1 class="display-2 text-white mb-4 animated slideInDown" runat="server" id="txtreport">Our Annual Reports</h1>
                <nav aria-label="breadcrumb animated slideInDown">
                    <ol class="breadcrumb justify-content-center mb-0">
                        <li class="breadcrumb-item"><a href="home.aspx" runat="server" id="accuei">Home</a></li>
                        <li class="breadcrumb-item"><a href="rapports.aspx" runat="server" id="rappor">Annual Reports</a></li>
                    </ol>
                </nav>
            </div>
        </div>
        <!-- Page Header End -->
   
 
<!-- Rapport Start -->
<div class="container-fluid py-5 bg-light">
    <div class="container">

        <!-- Titre -->
        <div class="text-center section-header pb-4 wow fadeIn" data-wow-delay=".3s">
            <h5 runat="server" id="reportact">Activity Reports</h5>
            <h1 runat="server" id="raportact">Our Recent Reports</h1>
        </div>

        <!-- Barre de recherche -->
        <div class="search-box">
            <input type="text" class="form-control" runat="server" id="txt_srch" placeholder="Search for a report...">
            <button type="button" runat="server" id="btnsearch" onserverclick="btn_srch_Click">
                <i class="bi bi-search"></i> Search
            </button>
        </div>

        <div class="text-center mb-4">
            <asp:Label ID="nbr" runat="server" Text="" Font-Bold="true"></asp:Label>
        </div>

        <!-- ListView -->
        <asp:ListView ID="lvRapports" runat="server">
            <LayoutTemplate>
                <div class="row g-4">
                    <asp:PlaceHolder runat="server" ID="itemPlaceholder"></asp:PlaceHolder>
                </div>
            </LayoutTemplate>

            <ItemTemplate>
                <div class="col-lg-4 col-md-6">
                    <div class="report-card text-center">
                        <div class="report-icon">
                            <i class="bi bi-file-earmark-text"></i>
                        </div>
                        <div class="report-title"><%# Eval("titre") %></div>
                        <div class="report-desc">
                            <%# Eval("description") != null ? Eval("description").ToString().Length > 100 ? Eval("description").ToString().Substring(0, 100) + "..." : Eval("description").ToString() : "" %>
                        </div>
                        <a class="report-link" href='<%# "../files/report/" + Eval("Pdf") %>' target="_blank">
                            <i class="bi bi-box-arrow-up-right"></i> View Report
                        </a>
                    </div>
                </div>
            </ItemTemplate>

            <EmptyDataTemplate>
                <div class="no-result">
                    No reports found for your search.
                </div>
            </EmptyDataTemplate>
        </asp:ListView>
    </div>
</div>
<!-- Rapport End -->



    <!-- Services End -->
     <style>
    :root {
        --primary-color: #50B280;
    }

    .section-header h5 {
        color: var(--primary-color);
        font-weight: 600;
        text-transform: uppercase;
        letter-spacing: 1px;
    }

    .section-header h1 {
        font-weight: 700;
        color: #222;
    }

    /* Barre de recherche */
    .search-box {
        display: flex;
        align-items: center;
        justify-content: center;
        max-width: 500px;
        margin: 0 auto 30px;
    }

    .search-box input {
        border: 2px solid var(--primary-color);
        border-right: none;
        border-radius: 50px 0 0 50px;
        padding: 10px 20px;
        outline: none;
        width: 100%;
    }

    .search-box button {
        border-radius: 0 50px 50px 0;
        background-color: var(--primary-color);
        border: none;
        color: white;
        padding: 10px 25px;
        transition: 0.3s;
    }

    .search-box button:hover {
        background-color: #3e946a;
    }

    /* Carte rapport */
    .report-card {
        background: #fff;
        border-radius: 12px;
        padding: 25px;
        border: 1px solid #eaeaea;
        transition: all 0.3s ease;
        height: 100%;
        box-shadow: 0 4px 8px rgba(0, 0, 0, 0.05);
    }

    .report-card:hover {
        transform: translateY(-5px);
        box-shadow: 0 8px 20px rgba(0, 0, 0, 0.1);
    }

    .report-icon {
        background-color: var(--primary-color);
        color: white;
        font-size: 30px;
        border-radius: 50%;
        padding: 15px;
        display: inline-flex;
        align-items: center;
        justify-content: center;
        width: 60px;
        height: 60px;
        margin-bottom: 15px;
    }

    .report-title {
        font-weight: 600;
        color: var(--primary-color);
        font-size: 18px;
        margin-bottom: 10px;
    }

    .report-desc {
        color: #555;
        font-size: 14px;
        min-height: 60px;
    }

    .report-link {
        display: inline-block;
        margin-top: 15px;
        color: #fff;
        background: var(--primary-color);
        padding: 8px 20px;
        border-radius: 30px;
        text-decoration: none;
        transition: 0.3s;
        font-size: 14px;
    }

    .report-link:hover {
        background: #3e946a;
        color: #fff;
        text-decoration: none;
    }

    .no-result {
        text-align: center;
        padding: 50px 0;
        color: #777;
        font-style: italic;
    }
</style>

</asp:Content>
