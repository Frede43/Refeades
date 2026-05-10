<%@ Page Title="" Language="C#" MasterPageFile="~/PageMaster.Master" AutoEventWireup="true" CodeBehind="gallerie.aspx.cs" Inherits="Website.gallerie" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Header Start -->
<div class="container-fluid page-header py-5" runat="server" id="sectreport" style="background-image: url('images/bg_gallery.jpg'); background-size: cover;">
    <div class="container text-center py-5">
        <h1 class="display-2 text-white mb-4 animated slideInDown">Gallery</h1>
        <nav aria-label="breadcrumb animated slideInDown">
            <ol class="breadcrumb justify-content-center mb-0">
                <li class="breadcrumb-item"><a href="#">Home</a></li>
                <li class="breadcrumb-item"><a href="#">Pages</a></li>
                <li class="breadcrumb-item active text-white">Gallery</li>
            </ol>
        </nav>
    </div>
</div>
<!-- Page Header End -->


<!-- Galerie Start -->
<div class="container-fluid py-5 bg-light">
    <div class="container">

        <!-- Titre -->
        <div class="text-center section-header pb-4 wow fadeIn" data-wow-delay=".3s">
            <h5>Our Memories in Images</h5>
            <h1>Photo Gallery of the Organization</h1>
        </div>

        <!-- ListView Galerie -->
        <asp:ListView ID="lvGalerie" runat="server">
            <LayoutTemplate>
                <div class="row g-4 justify-content-center">
                    <asp:PlaceHolder runat="server" ID="itemPlaceholder"></asp:PlaceHolder>
                </div>
            </LayoutTemplate>

            <ItemTemplate>
                <div class="col-lg-4 col-md-6 gallery-item" data-category='<%# Eval("NMSERV") %>'>
                    <div class="gallery-card position-relative overflow-hidden rounded shadow-sm">
                        <img src='<%# "../files/galrie/" + Eval("PHOTO") %>' alt='<%# Eval("NMSERV") %>' class="img-fluid gallery-img">
                        <div class="gallery-overlay">
                            <h5 class="text-white mb-2"><%# Eval("NMSERV") %></h5>
                            <a href='<%# "../files/galrie/" + Eval("PHOTO") %>' data-lightbox="galerie" data-title='<%# Eval("NMSERV") %>' class="btn btn-light btn-sm rounded-pill">
                                <i class="bi bi-eye"></i> View
                            </a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>

            <EmptyDataTemplate>
                <div class="no-result">
                    Aucune photo disponible pour le moment.
                </div>
            </EmptyDataTemplate>
        </asp:ListView>
    </div>
</div>
<!-- Galerie End -->


<!-- Styles -->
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

    /* Filtres */
    .filter-btn {
        background: none;
        border: 2px solid var(--primary-color);
        color: var(--primary-color);
        padding: 8px 20px;
        border-radius: 25px;
        margin: 0 5px;
        transition: all 0.3s;
    }

    .filter-btn:hover,
    .filter-btn.active {
        background-color: var(--primary-color);
        color: white;
    }

    /* Cartes galerie */
    .gallery-card {
        position: relative;
        cursor: pointer;
        border-radius: 12px;
        overflow: hidden;
        transition: transform 0.4s ease;
    }

    .gallery-card:hover {
        transform: scale(1.03);
    }

    .gallery-img {
        width: 100%;
        height: 260px;
        object-fit: cover;
        transition: opacity 0.3s ease;
    }

    .gallery-overlay {
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background: rgba(80, 178, 128, 0.85);
        color: white;
        display: flex;
        flex-direction: column;
        justify-content: center;
        align-items: center;
        opacity: 0;
        transition: opacity 0.3s ease;
        text-align: center;
        padding: 20px;
    }

    .gallery-card:hover .gallery-overlay {
        opacity: 1;
    }

    .no-result {
        text-align: center;
        padding: 50px 0;
        color: #777;
        font-style: italic;
    }
</style>

<!-- Lightbox (pour afficher les images en grand) -->
<link href="https://cdnjs.cloudflare.com/ajax/libs/lightbox2/2.11.3/css/lightbox.min.css" rel="stylesheet">
<script src="https://cdnjs.cloudflare.com/ajax/libs/lightbox2/2.11.3/js/lightbox.min.js"></script>

<!-- Filtrage JS -->
<script>
    document.querySelectorAll('.filter-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.filter-btn').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');

            const filter = btn.getAttribute('data-filter');
            document.querySelectorAll('.gallery-item').forEach(item => {
                item.style.display = (filter === 'all' || item.dataset.category === filter) ? 'block' : 'none';
            });
        });
    });
</script>

</asp:Content>
