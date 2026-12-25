/*global
    piranha
*/

Vue.component("htmlraw-block", {
    props: ["uid", "toolbar", "model"],
    data: ()=>({
        activeTab: "Html"
    }),
    methods: {
        chooseTab: function (e) {
            this.activeTab = e.meta.id;
        }
    },
    computed: {
        tabs: function () {
            return this.model.slice(0, 3);
        }
    },
    mounted: function (){
        this.activeTab = this.model[0].meta.id;
        if (!this.model[3].model.value)
            this.model[3].model.value = (Math.random() + "").substr(2, 18)+".cshtml";
        console.log(this.uid, this.toolbar, this.model)
    },
    beforeDestroy: function () {
        console.log("can remove template file")
    },
    template:
        `
        <div>
            <div class="btn-group" role="group" aria-label="Basic example">
                <button :key="item.meta.id" v-for="item in tabs" type="button" class="btn" :class="{'btn-secondary':item.meta.id == activeTab, 'btn-light':item.meta.id != activeTab}" @click="chooseTab(item)">{{item.meta.name}}</button>
            </div>
            <code-editor-field :key="item.meta.id" v-for="item in tabs" v-if="item.meta.id == activeTab" :uid="item.meta.uid" :toolbar="'tb-'+item.meta.uid" :model="item.model" :meta="item.meta"></code-editor-field>
        </div>
        `
});