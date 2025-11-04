window.addEventListener("load", function () {
    document.querySelector("#btnPage").addEventListener("click", LoadMore);
    function LoadMore() {
        let p = document.querySelector("#pn").value;
        let pagenumber = parseInt(p);
        let url = "Home/IndexPage?pagenumber=" + pagenumber;
        fetch(url).
            then(response => response.json()).
            then(data => {
                data.forEach(function (item) {
                    let r = '<div class="col-6 mt-4 px-4">';
                    r+= '<div class="card border-info bg-white rounded">';
                    r += '<div class="card-body">';
                    r += '<img src="images/' + item.image + '" class="laptopimage" alt="laptop" />';
                    r += '<div class="text-info py-4">';
                    r += '<b>' + item.laptopName + '</b><br/>';
                    r += '<span>' + item.processor + '</span> / ';
                    r += '<span>' + item.ssd + '</span> / ';
                    r += '<span>' + item.ram + '</span>';
                    r += '</div>';
                    r += '<div>';
                    r += '<a href="Home/Laptopspecification/' + item.laptopId+'" class="btn btn-info text-secondary">View Specification</a >';
                    r += '</div>';
                    r += '</div>';
                    r += '</div>';
                    r += '</div>';
                    document.querySelector("#result").innerHTML += r;
                });
            });
        document.querySelector("#pn").value = pagenumber + 1;
        let m = document.querySelector("#max").value;
        if (p == m) {
            document.querySelector("#btnPage").style.display = "none";
        }
    }
});
