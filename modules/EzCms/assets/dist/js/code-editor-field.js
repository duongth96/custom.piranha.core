Vue.component("code-editor-field", {
    props: ["uid", "toolbar", "model", "meta"],
    mounted: function (){
        /*
            * This HTML raw render by Razor view
            * 1. Support full Razor syntax and Razor helper
            * 2. Support Piranha service helper
            * - @WebApp
        */
        if(!this.model.value)
            this.model.value = "\n\n";
        const view = new codemirror.EditorView({
            parent: document.getElementById(this.uid),
            doc: this.model.value,
            extensions: [
                codemirror.basicSetup
            ]
        });
        console.log(view);
    },
    template:
        `
        <div :id="uid"></div>
        `
});