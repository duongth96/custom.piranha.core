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
        isEmpty: function () {
            //return piranha.utils.isEmptyText(this.model.body.value);
        }
    },
    mounted: function (){
        this.activeTab = this.model[0].meta.id;
        console.log(this.uid, this.toolbar, this.model)
    },
    template:
        `
        <div>
            <div class="btn-group" role="group" aria-label="Basic example">
                <button v-for="item in model" type="button" class="btn" :class="{'btn-secondary':item.meta.id == activeTab, 'btn-light':item.meta.id != activeTab}" @click="chooseTab(item)">{{item.meta.name}}</button>
            </div>
            <code-editor-field v-for="item in model" v-if="item.meta.id == activeTab" :uid="item.meta.uid" :toolbar="'tb-'+item.meta.uid" :model="item.model" :meta="item.meta"></code-editor-field>
        </div>
        `
});